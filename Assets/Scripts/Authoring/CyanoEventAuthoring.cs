using UnityEngine;
using Unity.Entities;
using Cyano.Components;
using Unity.Mathematics;

namespace Cyano.Authoring
{
    [AddComponentMenu("Cyano/Cyano Event Authoring")]
    public class CyanoEventAuthoring : MonoBehaviour
    {
        // This MonoBehaviour runs in the Editor on your GameObject.
        // It doesn't do anything at runtime!
        
        public class Baker : Baker<CyanoEventAuthoring>
        {
            public override void Bake(CyanoEventAuthoring authoring)
            {
                // 1. Get the Entity corresponding to this GameObject
                // TransformUsageFlags.Dynamic means this entity will move (it has a transform)
                var entity = GetEntity(TransformUsageFlags.Dynamic);

                // 2. Add the ECS Component "CyanoEventData" to it.
                // This ensures that when the Prefab is instantiated, it already has this data structure.
                AddComponent(entity, new CyanoEventData
                {
                    Severity = 0,
                    BloomIndex = 0,
                    Age = 0,
                    TargetPosition = float3.zero
                });
            }
        }
    }
}
