using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using System.Linq;
using System;

namespace Cyano.Editor
{
    public class TerrainGenerator : EditorWindow
    {
        private string _manifestPath = "Assets/SOURCE_DATA/PROCESSED_HEIGHT_MAPS/terrain_manifest.varsinais.json";
        private string _outputPath = "Assets/GeneratedTerrain";
        private float _heightMultiplier = 0.1f; // Reduced to 0.1 as requested
        private int _chunksPerTerrain = 4; // 4x128 = 512 resolution

        [MenuItem("Cyano/Terrain Generator")]
        public static void ShowWindow()
        {
            GetWindow<TerrainGenerator>("Terrain Generator");
        }

        private void OnGUI()
        {
            GUILayout.Label("Terrain Generation Settings", EditorStyles.boldLabel);

            _manifestPath = EditorGUILayout.TextField("Manifest Path", _manifestPath);
            _outputPath = EditorGUILayout.TextField("Output Path", _outputPath);
            _heightMultiplier = EditorGUILayout.FloatField("Height Multiplier", _heightMultiplier);
            _chunksPerTerrain = EditorGUILayout.IntField("Chunks Per Terrain (Side)", _chunksPerTerrain);

            if (GUILayout.Button("Generate Terrain"))
            {
                Generate();
            }
        }

        private void Generate()
        {
            if (!File.Exists(_manifestPath))
            {
                Debug.LogError($"Manifest not found at {_manifestPath}");
                return;
            }

            if (!Directory.Exists(_outputPath))
            {
                Directory.CreateDirectory(_outputPath);
            }

            string json = File.ReadAllText(_manifestPath);
            TerrainManifest manifest = JsonUtility.FromJson<TerrainManifest>(json);

            if (manifest == null || manifest.tiles == null)
            {
                Debug.LogError("Failed to parse manifest. Ensure JSON format matches TerrainManifest class.");
                return;
            }

            Debug.Log($"Loaded manifest. Found {manifest.tiles.Length} tiles.");

            // Group tiles by coordinates
            var tileMap = new Dictionary<Vector2Int, TerrainTile>();
            int minX = int.MaxValue, minZ = int.MaxValue;
            int maxX = int.MinValue, maxZ = int.MinValue;

            foreach (var tile in manifest.tiles)
            {
                // Parse ID f0000_x0000_z0000
                var parts = tile.chunk_id.Split('_');
                if (parts.Length < 3) continue;

                int x = int.Parse(parts[1].Substring(1));
                int z = int.Parse(parts[2].Substring(1));
                
                tileMap[new Vector2Int(x, z)] = tile;

                if (x < minX) minX = x;
                if (x > maxX) maxX = x;
                if (z < minZ) minZ = z;
                if (z > maxZ) maxZ = z;
            }

            int chunkSize = manifest.chunk_size;
            int terrainRes = chunkSize * _chunksPerTerrain;
            
            // Iterate through the grid in steps of _chunksPerTerrain
            for (int x = minX; x <= maxX; x += _chunksPerTerrain)
            {
                for (int z = minZ; z <= maxZ; z += _chunksPerTerrain)
                {
                    CreateTerrainChunk(x, z, terrainRes, tileMap, manifest);
                }
            }

            AssetDatabase.Refresh();
            Debug.Log("Terrain generation complete.");
        }

        private void CreateTerrainChunk(int startX, int startZ, int resolution, Dictionary<Vector2Int, TerrainTile> tileMap, TerrainManifest manifest)
        {
            TerrainData terrainData = new TerrainData();
            terrainData.heightmapResolution = resolution + 1;
            // Apply height multiplier to the Y axis
            terrainData.size = new Vector3(1000 * _chunksPerTerrain, 1000 * _heightMultiplier, 1000 * _chunksPerTerrain);

            float[,] heights = new float[resolution + 1, resolution + 1];
            bool hasData = false;

            // Fill heights
            for (int cx = 0; cx < _chunksPerTerrain; cx++)
            {
                for (int cz = 0; cz < _chunksPerTerrain; cz++)
                {
                    int currentX = startX + cx;
                    int currentZ = startZ + cz;
                    
                    if (tileMap.TryGetValue(new Vector2Int(currentX, currentZ), out TerrainTile tile))
                    {
                        string texPath = Path.Combine(Path.GetDirectoryName(_manifestPath), tile.texture_path);
                        if (File.Exists(texPath))
                        {
                            byte[] fileData = File.ReadAllBytes(texPath);
                            Texture2D tex = new Texture2D(2, 2);
                            tex.LoadImage(fileData); // Auto-resizes

                            // Copy pixels to heights array
                            // Note: Terrain heights are [y, x]
                            for (int py = 0; py < tex.height; py++)
                            {
                                for (int px = 0; px < tex.width; px++)
                                {
                                    // Calculate position in the large heightmap
                                    int targetX = cx * manifest.chunk_size + px;
                                    int targetY = cz * manifest.chunk_size + py;

                                    // Normalize pixel value (0-1)
                                    // If 16-bit, LoadImage might load as RGB. We assume grayscale.
                                    // User requested inversion: Lighter should be higher.
                                    // If the source is "Depth" (White = Deep), then we need 1.0 - value to get Height.
                                    // Or if the user observes "Dark is High" currently, we invert to fix it.
                                    float h = 1.0f - tex.GetPixel(px, py).r; 
                                    
                                    // Apply scale from manifest if needed, or just use raw 0-1
                                    // manifest.tiles[0].height_scale could be used here
                                    
                                    heights[targetY, targetX] = h;
                                }
                            }
                            hasData = true;
                        }
                    }
                }
            }

            if (!hasData) return; // Skip empty chunks

            // Fix edges: Copy second-to-last row/col to last row/col to prevent zero-drop
            // Ideally we would read the next chunk's first row/col, but this is a quick fix.
            int res = resolution;
            for (int i = 0; i < res; i++)
            {
                heights[res, i] = heights[res - 1, i]; // Top edge
                heights[i, res] = heights[i, res - 1]; // Right edge
            }
            heights[res, res] = heights[res - 1, res - 1]; // Corner

            terrainData.SetHeights(0, 0, heights);
            
            string assetPath = $"{_outputPath}/Terrain_{startX}_{startZ}.asset";
            AssetDatabase.CreateAsset(terrainData, assetPath);

            // Create GameObject
            GameObject terrainObj = Terrain.CreateTerrainGameObject(terrainData);
            terrainObj.name = $"Terrain_{startX}_{startZ}";
            
            // Position it
            // We need to calculate world position based on startX/startZ and chunk world bounds
            // For now, simple grid positioning
            // Assuming 1024m per chunk based on manifest "size": [1024.0, 1024.0]
            float worldSize = 1024f;
            terrainObj.transform.position = new Vector3(startX * worldSize, 0, startZ * worldSize);
        }
    }

    // JSON Data Structures
    [Serializable]
    public class TerrainManifest
    {
        public int chunk_size;
        public TerrainTile[] tiles;
    }

    [Serializable]
    public class TerrainTile
    {
        public string chunk_id;
        public string texture_path;
        public TerrainBounds bounds_world;
        public float height_scale;
    }

    [Serializable]
    public class TerrainBounds
    {
        public float[] origin;
        public float[] size;
    }
}
