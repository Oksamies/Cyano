using UnityEngine;

namespace Cyano.MonoBehaviours
{
    public class TerrainManager : MonoBehaviour
    {
        [SerializeField] private Material _terrainMaterial;
        [SerializeField] private bool _autoConnectNeighbors = true;

        private void Start()
        {
            if (_autoConnectNeighbors)
            {
                ConnectNeighbors();
            }

            if (_terrainMaterial != null)
            {
                ApplyMaterial();
            }
        }

        [ContextMenu("Connect Neighbors")]
        public void ConnectNeighbors()
        {
            Terrain[] terrains = FindObjectsOfType<Terrain>();
            foreach (var t in terrains)
            {
                Terrain left = null, top = null, right = null, bottom = null;
                
                // Simple neighbor finding based on position and size
                // This assumes a grid layout
                Vector3 pos = t.transform.position;
                Vector3 size = t.terrainData.size;

                foreach (var other in terrains)
                {
                    if (other == t) continue;

                    Vector3 otherPos = other.transform.position;
                    
                    // Check Left
                    if (Mathf.Approximately(otherPos.x + size.x, pos.x) && Mathf.Approximately(otherPos.z, pos.z))
                        left = other;
                    
                    // Check Right
                    if (Mathf.Approximately(otherPos.x - size.x, pos.x) && Mathf.Approximately(otherPos.z, pos.z))
                        right = other;

                    // Check Top (Z+)
                    if (Mathf.Approximately(otherPos.z - size.z, pos.z) && Mathf.Approximately(otherPos.x, pos.x))
                        top = other;

                    // Check Bottom (Z-)
                    if (Mathf.Approximately(otherPos.z + size.z, pos.z) && Mathf.Approximately(otherPos.x, pos.x))
                        bottom = other;
                }

                t.SetNeighbors(left, top, right, bottom);
            }
            
            Debug.Log($"Connected neighbors for {terrains.Length} terrains.");
        }

        private void ApplyMaterial()
        {
            Terrain[] terrains = FindObjectsOfType<Terrain>();
            foreach (var t in terrains)
            {
                t.materialTemplate = _terrainMaterial;
            }
        }
    }
}
