using System.Text;
using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;
using UnityEngine;

namespace ECS {
    // [UpdateAfter(typeof(ObstacleSpawnerSystem))]
    [UpdateBefore(typeof(TransformSystemGroup))]
    public partial struct HexGridSpawnerSystem : ISystem {
        [BurstCompile]
        public void OnCreate(ref SystemState state) {
            state.RequireForUpdate<NeedsHexSpawn>();
            state.RequireForUpdate<PuzzleConfig>();
        }

        private float3 AxialFlatToWorld(int q, int r, float hexSize) {
            var x = hexSize * 1.5f * q;
            var z = hexSize * math.sqrt(3f) * (r + q * 0.5f);
            return new float3(x, 0f, z);
        }

        // Offset coordinate system
        // Odd-row offset layout
        // Pointy-top hex layout
        private float3 EvenQFlatToWorld(int col, int row, float hexSize) {
            var x = hexSize * 1.5f * col;
            var  y = hexSize * math.sqrt(3f) * (row + 0.5f * (col & 1));
            return new float3(x, y, 0);
        }


        // [BurstCompile]
        public void OnUpdate(ref SystemState state) {
            // We only want to spawn players in one frame. Disabling the system stops it from updating again after this one time.
            state.Enabled = false;

            var config = SystemAPI.GetSingleton<PuzzleConfig>();

            var rows = config.XCount;
            var cols = config.YCount;
            var hexScale = config.HexScale;
            var visualSize = config.VisualSize;
            var hexWidth = config.HexWidth;

            var log = new StringBuilder();

            for (var r = 0; r < rows; r++) {
                for (var q = 0; q < cols; q++) {
                    var hex = state.EntityManager.Instantiate(config.HexPrefab);

                    var localPos = EvenQFlatToWorld(q, r, hexWidth);
                    log.Append(localPos + "\n");

                    state.EntityManager.SetComponentData(hex, new LocalTransform {
                        Position = localPos,
                        Rotation = quaternion.identity,
                        Scale = hexScale
                    });
                }
            }

            Debug.Log(log.ToString());
        }
    }
}