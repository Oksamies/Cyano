using Unity.Burst;
using Unity.Entities;
using Unity.Transforms;
using Cyano.Components;

namespace Cyano.Systems
{
    [BurstCompile]
    public partial struct CyanoEventSystem : ISystem
    {
        [BurstCompile]
        public void OnUpdate(ref SystemState state)
        {
            float deltaTime = SystemAPI.Time.DeltaTime;

            foreach (var (transform, eventData) in SystemAPI.Query<RefRW<LocalTransform>, RefRW<CyanoEventData>>())
            {
                // Update Age
                eventData.ValueRW.Age += deltaTime;

                // Visual Logic: Scale based on Severity (Bloom Index 0-4)
                // Base scale 100m + (Severity * 200m)
                float targetScale = 100f + (eventData.ValueRO.Severity * 200f);
                
                // Simple animation or just set it
                transform.ValueRW.Scale = targetScale;
            }
        }
    }
}
