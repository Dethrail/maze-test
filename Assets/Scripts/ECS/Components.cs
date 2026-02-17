using Unity.Entities;
using Unity.Entities.Serialization;
using Unity.Mathematics;
using UnityEngine;

namespace ECS {
    public struct ClickInput : IComponentData {
        public float3 WorldPosition;
        public bool Clicked;
    }

    public struct HexCoord : IComponentData {
        public int Q;
        public int R;
    }

    public struct HexGrid : IComponentData {
        public int Radius; // hex radius or size
        public float HexSize; // world size of a hex
    }

    public struct Walkable : IComponentData {
    }

    public struct Wall : IComponentData {
    }

    public struct HexIndex : IComponentData {
        public int Value;
    }

    public struct HexNeighbors : IBufferElementData {
        public int NeighborIndex;
    }

    public struct NeedsHexSpawn : IComponentData {
    }

    public struct HexPrefab : IComponentData {
        public Entity Value;
    }

    public struct PuzzleConfig : IComponentData {
        public Entity HexPrefab;
        public float HexScale;
        public float HexWidth;
        public float VisualSize;
        public int XCount;
        public int YCount;
    }
    
    struct Selected : IComponentData {}
}