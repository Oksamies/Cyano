using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;
using UnityEngine.InputSystem;
using Cyano.Authoring;
using Cyano.Components;
using Cyano.Data;
using Cyano.Utils;

namespace Cyano.Systems
{
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial class CyanoInitializationSystem : SystemBase
    {
        protected override void OnCreate()
        {
            RequireForUpdate<CyanoSpawnerConfig>();
            RequireForUpdate<CyanoSourceData>();
        }

        protected override void OnUpdate()
        {
            Debug.Log("[CyanoInitializationSystem] OnUpdate running...");

            var commandBuffer = new EntityCommandBuffer(World.UpdateAllocator.ToAllocator);

            // Use SystemAPI.Query instead of Entities.ForEach for better stability with managed components
            foreach (var (config, sourceData, entity) in SystemAPI.Query<RefRO<CyanoSpawnerConfig>, CyanoSourceData>().WithEntityAccess())
            {
                // Parse JSON
                var root = JsonUtility.FromJson<CyanoRoot>(sourceData.JsonContent);
                if (root == null || root.ticks == null)
                {
                    Debug.LogError("CyanoInitializationSystem: Failed to parse JSON.");
                    commandBuffer.RemoveComponent<CyanoSourceData>(entity); // Stop trying
                    continue;
                }

                // Setup GeoUtils settings
                var settings = new TerrainSettingsData
                {
                    MinLatitude = config.ValueRO.MinLat,
                    MaxLatitude = config.ValueRO.MaxLat,
                    MinLongitude = config.ValueRO.MinLon,
                    MaxLongitude = config.ValueRO.MaxLon,
                    SizeKm = new float2(100, 60) // Should match terrain generation
                };

                int count = 0;
                foreach (var tick in root.ticks)
                {
                    if (tick.events == null) continue;

                    foreach (var evt in tick.events)
                    {
                        // Calculate position
                        float3 position = GeoUtils.LatLonToWorld(evt.lat, evt.lon, settings);

                        if (count < 5)
                        {
                            Debug.Log($"[CyanoInit] Spawning Event {evt.id} at Lat/Lon: {evt.lat}, {evt.lon} -> World: {position}");
                        }

                        // Instantiate
                        var newEntity = commandBuffer.Instantiate(config.ValueRO.EventPrefab);

                        // Set Position
                        commandBuffer.SetComponent(newEntity, LocalTransform.FromPosition(position));

                        // Set Data
                        commandBuffer.SetComponent(newEntity, new CyanoEventData
                        {
                            Severity = evt.bloom_index,
                            BloomIndex = evt.bloom_index,
                            Age = 0,
                            TargetPosition = position
                        });

                        count++;
                    }
                }

                Debug.Log($"CyanoInitializationSystem: Spawned {count} entities.");

                // Remove the source data so we don't run again
                commandBuffer.RemoveComponent<CyanoSourceData>(entity);
            }

            commandBuffer.Playback(EntityManager);
            commandBuffer.Dispose();
        }
    }
}
