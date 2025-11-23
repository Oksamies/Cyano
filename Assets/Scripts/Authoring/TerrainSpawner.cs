using UnityEngine;
using Unity.Entities;
using Unity.Mathematics;
using Cyano.Components;

namespace Cyano.Authoring
{
    public class TerrainSpawner : MonoBehaviour
    {
        [Header("World Bounds")]
        [SerializeField] private double _minLatitude;
        [SerializeField] private double _maxLatitude;
        [SerializeField] private double _minLongitude;
        [SerializeField] private double _maxLongitude;
        
        [Header("Terrain Config")]
        [SerializeField] private Vector2 _sizeKm = new Vector2(100, 60);

        private void Awake()
        {
            var entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;
            var entity = entityManager.CreateEntity();

            entityManager.AddComponentData(entity, new TerrainSettingsData
            {
                MinLatitude = _minLatitude,
                MaxLatitude = _maxLatitude,
                MinLongitude = _minLongitude,
                MaxLongitude = _maxLongitude,
                SizeKm = _sizeKm
            });

            entityManager.SetName(entity, "TerrainSettings");
            
            Debug.Log("Terrain Entity Spawned with Settings.");
        }
    }
}
