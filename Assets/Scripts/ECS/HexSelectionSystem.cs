using Unity.Entities;
using Unity.Mathematics;

namespace ECS {
    [UpdateInGroup(typeof(SimulationSystemGroup))]
    public partial struct HexSelectionSystem : ISystem {
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<ClickInput>();
        }

        public void OnUpdate(ref SystemState state) {
            var input = SystemAPI.GetSingleton<ClickInput>();
            if (!input.Clicked) {
                return;
            }

            var hexSize = 0.5f; // flat-top width=1

            var axial = WorldToAxial(input.WorldPosition, hexSize);
            var rounded = AxialRound(axial);

            foreach (var (coord, entity) in
                     SystemAPI.Query<RefRO<HexCoord>>().WithEntityAccess()) {
                if (coord.ValueRO.Q == rounded.x &&
                    coord.ValueRO.R == rounded.y) {
                    state.EntityManager.AddComponent<Selected>(entity);
                }
            }

            input.Clicked = false;
            SystemAPI.SetSingleton(input);
        }

        public static int2 AxialRound(float2 axial) {
            var x = axial.x;
            var z = axial.y;
            var y = -x - z;

            var rx = (int)math.round(x);
            var ry = (int)math.round(y);
            var rz = (int)math.round(z);

            var dx = math.abs(rx - x);
            var dy = math.abs(ry - y);
            var dz = math.abs(rz - z);

            if (dx > dy && dx > dz) {
                rx = -ry - rz;
            }
            else if (dy > dz) {
                ry = -rx - rz;
            }
            else {
                rz = -rx - ry;
            }

            return new int2(rx, rz);
        }

        public static float2 WorldToAxial(float3 world, float hexSize) {
            var q = (2f / 3f * world.x) / hexSize;
            var r = (-1f / 3f * world.x + math.sqrt(3f) / 3f * world.z) / hexSize;

            return new float2(q, r);
        }
    }
}