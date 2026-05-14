using System;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;

[CreateAssetMenu(menuName = "GameSO/Level Data", fileName = "LevelData")]
public class LevelData : ScriptableObject
{
    public int width;
    public int height;
    public List<LineData> lines = new List<LineData>();

    [Serializable]
    public class LineData
    {
        public string id;
        public List<Vector2Int> turnCells = new List<Vector2Int>();

        [Header("Override Visual (optional)")]
        public bool overrideVisual = false;

        [Range(0.02f, 1f)] public float lineWidth = 0.3f;
        public bool roundStartCap = true;
        [Range(2, 24)] public int startCapSegments = 10;
        [Range(0f, 0.45f)] public float amplitudeCells = 0.22f;
        [Range(0.5f, 6f)] public float wavelengthCells = 2.2f;

        [Header("Head (per line)")]
        public SkeletonAnimation headPrefab;
        public float headForwardOffsetCells = 0f;
        public float headSideOffsetCells = 0f;
        public float headDownAlongLineCells = 0f;

        public Material material;
    }

    [Header("Random Visual Pool (7 types)")]
    public List<VisualType> visualPool = new List<VisualType>();

    [Serializable]
    public class VisualType
    {
        public string name;
        public Material material;
        public SkeletonAnimation headPrefab;

        public float headForwardOffsetCells = 0f;
        public float headSideOffsetCells = 0f;
        public float headDownAlongLineCells = 0f;
    }

}
