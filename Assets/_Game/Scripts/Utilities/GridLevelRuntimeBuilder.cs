using System.Collections.Generic;
using UnityEngine;

public class GridLevelRuntimeBuilder : MonoBehaviour
{
    [Header("Refs")]
    public GridManager grid;
    public Transform linesRoot;

    [Header("Prefab")]
    public GridWavyLineMesh linePrefab;

    [Header("Level Data")]
    public LevelData level;

    [Header("Options")]
    public bool buildOnAwake = true;
    public bool clearBeforeBuild = true;

    void Awake()
    {
        if (buildOnAwake)
            Build();
    }

    [ContextMenu("Build Now")]
    public void Build()
    {
        if (!grid || !linePrefab || !level)
        {
            Debug.LogError("[GridLevelRuntimeBuilder] Missing refs (grid/linePrefab/level).");
            return;
        }

        if (level.visualPool == null || level.visualPool.Count == 0)
        {
            Debug.LogError("[GridLevelRuntimeBuilder] LevelData.visualPool is empty. Add 7 visual types first.");
            return;
        }

        if (!linesRoot) linesRoot = transform;
        if (clearBeforeBuild) ClearSpawned();

        for (int i = 0; i < level.lines.Count; i++)
        {
            var ld = level.lines[i];
            if (ld == null || ld.turnCells == null || ld.turnCells.Count < 2)
                continue;

            // 1) Spawn
            var line = Instantiate(linePrefab, linesRoot);
            line.gameObject.SetActive(true);

            // 2) Assign path first
            line.grid = grid;
            line.turnCells = new List<Vector2Int>(ld.turnCells);
            
            // 3) Decide visual: nếu line overrideVisual thì dùng ld, không thì random pool
            if (ld.overrideVisual)
            {
                ApplyFromLineData(line, ld);
            }
            else
            {
                var vt = level.visualPool[Random.Range(0, level.visualPool.Count)];
                ApplyFromVisualType(line, vt);
            }

            ApplyHeadOffsetByVerticalDirection(line, line.turnCells);

            // 4) Force rebuild once
            line.SendMessage("BakeBasePath", SendMessageOptions.DontRequireReceiver);
            line.SendMessage("BuildHead", SendMessageOptions.DontRequireReceiver);
            line.SendMessage("RebuildVisualAndCollider", SendMessageOptions.DontRequireReceiver);

            line.name = string.IsNullOrWhiteSpace(ld.id) ? $"Line_{i:00}" : ld.id;
        }
    }

    static void ApplyFromLineData(GridWavyLineMesh line, LevelData.LineData ld)
{
    // Visual params (override)
    line.lineWidth = ld.lineWidth;
    line.roundStartCap = ld.roundStartCap;
    line.startCapSegments = ld.startCapSegments;
    line.amplitudeCells = ld.amplitudeCells;
    line.wavelengthCells = ld.wavelengthCells;

    // Head
    if (ld.headPrefab != null) line.headPrefab = ld.headPrefab;
    line.headForwardOffsetCells = ld.headForwardOffsetCells;
    line.headSideOffsetCells = ld.headSideOffsetCells;
    line.headDownAlongLineCells = ld.headDownAlongLineCells;

    // Material
    if (ld.material != null)
        ApplyMaterial(line, ld.material);
}

static void ApplyFromVisualType(GridWavyLineMesh line, LevelData.VisualType vt)
{
    // CHỈ set màu + head + offsets
    if (vt.headPrefab != null) line.headPrefab = vt.headPrefab;

    line.headForwardOffsetCells = vt.headForwardOffsetCells;
    line.headSideOffsetCells = vt.headSideOffsetCells;
    line.headDownAlongLineCells = vt.headDownAlongLineCells;

    if (vt.material != null)
        ApplyMaterial(line, vt.material);
}

static void ApplyMaterial(GridWavyLineMesh line, Material mat)
{
    line.material = mat;
    if (line.meshRenderer != null) line.meshRenderer.sharedMaterial = mat;
    else
    {
        var mr = line.GetComponent<MeshRenderer>();
        if (mr != null) mr.sharedMaterial = mat;
    }
}

static void ApplyHeadOffsetByVerticalDirection(GridWavyLineMesh line, List<Vector2Int> turnCells)
{
    if (line == null || turnCells == null || turnCells.Count < 2) return;

    Vector2Int a = turnCells[turnCells.Count - 2];
    Vector2Int b = turnCells[turnCells.Count - 1];
    Vector2Int d = b - a;

    // chỉ áp cho line đi dọc (lên/xuống)
    if (d.y > 0)      ApplyUp(line);
    else if (d.y < 0) ApplyDown(line);
    // d.y == 0 => line ngang: giữ nguyên (hoặc bạn tự set thêm nếu muốn)
}

static void ApplyUp(GridWavyLineMesh line)
{
    line.headForwardOffsetCells = 0.3f;
    line.headDownAlongLineCells = 0.35f;
}

static void ApplyDown(GridWavyLineMesh line)
{
    line.headForwardOffsetCells = -0.3f;
    line.headDownAlongLineCells = -0.35f;
}




    [ContextMenu("Clear Spawned")]
    public void ClearSpawned()
    {
        if (!linesRoot) linesRoot = transform;

        for (int i = linesRoot.childCount - 1; i >= 0; i--)
            Destroy(linesRoot.GetChild(i).gameObject);
    }
}
