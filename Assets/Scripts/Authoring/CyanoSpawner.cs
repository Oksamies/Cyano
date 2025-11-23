using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;

namespace Cyano.Authoring
{
    // Configuration component (Blittable)
    public struct CyanoSpawnerConfig : IComponentData
    {
        public Entity EventPrefab;
        public double MinLat;
        public double MaxLat;
        public double MinLon;
        public double MaxLon;
    }

    // Data component (Managed, for JSON string)
    public class CyanoSourceData : IComponentData
    {
        public string JsonContent;
    }

    public class CyanoSpawner : MonoBehaviour
    {
        [Header("Source Data")]
        [SerializeField] private TextAsset _cyanoJsonFile;

        [Header("Simulation Settings")]
        [SerializeField] private GameObject _eventPrefab;
        [SerializeField] private double _minLat = 59.0;
        [SerializeField] private double _maxLat = 61.0;
        [SerializeField] private double _minLon = 21.0;
        [SerializeField] private double _maxLon = 26.0;

        public class Baker : Baker<CyanoSpawner>
        {
            public override void Bake(CyanoSpawner authoring)
            {
                if (authoring._eventPrefab == null)
                {
                    Debug.LogError($"[CyanoSpawner] Event Prefab is null on {authoring.name}");
                    return;
                }
                if (authoring._cyanoJsonFile == null)
                {
                    Debug.LogError($"[CyanoSpawner] JSON File is null on {authoring.name}");
                    return;
                }

                var entity = GetEntity(TransformUsageFlags.None);
                
                Debug.Log($"[CyanoSpawner] Baking CyanoSpawner for {authoring.name}. Entity: {entity.Index}");

                // Bake Config
                AddComponent(entity, new CyanoSpawnerConfig
                {
                    EventPrefab = GetEntity(authoring._eventPrefab, TransformUsageFlags.Dynamic),
                    MinLat = authoring._minLat,
                    MaxLat = authoring._maxLat,
                    MinLon = authoring._minLon,
                    MaxLon = authoring._maxLon
                });

                // Bake Data (Managed)
                AddComponentObject(entity, new CyanoSourceData
                {
                    JsonContent = authoring._cyanoJsonFile.text
                });
            }
        }
    }
}
