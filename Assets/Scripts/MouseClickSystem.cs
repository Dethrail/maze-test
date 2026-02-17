using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

namespace ECS {
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial struct MouseClickSystem : ISystem {
        
        public void OnCreate(ref SystemState state)
        {
            state.EntityManager.CreateSingleton(new ClickInput
            {
                Clicked = false
            });
            state.RequireForUpdate<ClickInput>();
        }
        
        public void OnUpdate(ref SystemState state) {
            if (!Input.GetMouseButtonDown(0)) {
                return;
            }

            Vector3 world = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            int x = (int)math.floor(world.x / 1.5f);
            int y = (int)math.floor(world.y / 1.5f);

            SystemAPI.SetSingleton(new ClickInput {
                WorldPosition = new float3(x, y, 0),
                Clicked = true
            });
            
            Debug.Log($"Mouse click: {x}, {y}");
        }
    }
}