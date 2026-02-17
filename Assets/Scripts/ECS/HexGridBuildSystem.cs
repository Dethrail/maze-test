using Unity.Entities;
using Unity.Transforms;
using Unity.Mathematics;

namespace ECS {
    [UpdateInGroup(typeof(InitializationSystemGroup))]
    public partial struct HexGridBuildSystem : ISystem {
        public void OnUpdate(ref SystemState state) {
            var ecb = new EntityCommandBuffer(state.WorldUpdateAllocator);

            // foreach (var (grid, prefab, gridEntity) in
            //          SystemAPI.Query<RefRO<HexGrid>, RefRO<HexPrefab>>()
            //              .WithAll<NeedsHexSpawn>()
            //              .WithEntityAccess()) {
            //     var index = 0;
            //     var radius = grid.ValueRO.Radius;
            //     var size = grid.ValueRO.HexSize;
            //
            //     // Hex range (Red Blob)
            //     for (var q = -radius; q <= radius; q++) {
            //         var rMin = math.max(-radius, -q - radius);
            //         var rMax = math.min(radius, -q + radius);
            //
            //         for (var r = rMin; r <= rMax; r++) {
            //             var hex = ecb.Instantiate(prefab.ValueRO.Value);
            //
            //             // ecb.SetComponent(hex, new LocalTransform
            //             // {
            //             //     Position = HexMath.AxialToWorld(q*100, r*100, 100),
            //             //     Rotation = quaternion.identity,
            //             //     Scale = 0.1f
            //             // });
            //             
            //             ecb.SetComponent(hex, LocalTransform.FromPositionRotationScale(
            //                 HexMath.AxialToWorld(q, r, size),
            //                 quaternion.identity,
            //                 0.1f
            //             ));
            //             
            //             ecb.AddComponent(hex, new HexCoord {
            //                 Q = q,
            //                 R = r
            //             });
            //
            //             ecb.AddComponent(hex, new HexIndex {
            //                 Value = index++
            //             });
            //
            //             ecb.SetComponent(hex, LocalTransform.FromPosition(
            //                 HexMath.AxialToWorld(q, r, size)
            //             ));
            //             break;
            //         }
            //         break;
            //     }
            //
            //     // Build once
            //     ecb.RemoveComponent<NeedsHexSpawn>(gridEntity);
            // }
            //
            // ecb.Playback(state.EntityManager);
        }
    }
}