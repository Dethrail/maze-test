using Unity.Entities;
using UnityEngine;

namespace ECS {
    public class ConfigAuthoring : MonoBehaviour {
        public GameObject hexPrefab;
        public float hexScale;
        public float hexWidth;
        public float visualSize;
        public int xCount;
        public int yCount;

        private class ConfigBaker : Baker<ConfigAuthoring> {
            public override void Bake(ConfigAuthoring authoring) {
                var entity = GetEntity(TransformUsageFlags.None);

                AddComponent(entity, new PuzzleConfig {
                        HexPrefab = GetEntity(authoring.hexPrefab, TransformUsageFlags.Dynamic),
                        
                        HexScale = authoring.hexScale,
                        HexWidth = authoring.hexWidth,
                        VisualSize= authoring.visualSize,
                        XCount = authoring.xCount,
                        YCount = authoring.yCount
                    }
                );
                
                AddComponent<NeedsHexSpawn>(entity);
            }
        }
    }
}