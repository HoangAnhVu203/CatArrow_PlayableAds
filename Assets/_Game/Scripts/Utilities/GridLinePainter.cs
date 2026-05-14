#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.Collections.Generic;

[ExecuteInEditMode]
public class GridLinePainter : MonoBehaviour
{
    public GridManager grid;
    public LevelData level;

    [Header("Paint State")]
    public bool painting;
    public int currentLineIndex = -1;

    void OnDrawGizmos()
{
    if (grid == null || level == null) return;

    // Vẽ tất cả lines đã có trong LevelData
    for (int li = 0; li < level.lines.Count; li++)
    {
        var line = level.lines[li];
        if (line == null || line.turnCells == null || line.turnCells.Count < 2) continue;

        // line hiện tại thì màu nổi hơn
        bool isCurrent = painting && (li == currentLineIndex);
        Gizmos.color = isCurrent ? Color.yellow : new Color(1f, 1f, 1f, 0.45f);

        var cells = line.turnCells;

        // vẽ segment
        for (int i = 1; i < cells.Count; i++)
        {
            Vector3 a = grid.CellToWorld(cells[i - 1]);
            Vector3 b = grid.CellToWorld(cells[i]);
            Gizmos.DrawLine(a, b);
        }

        // vẽ điểm (nhỏ)
        float r = grid.cellSize * (isCurrent ? 0.12f : 0.07f);
        for (int i = 0; i < cells.Count; i++)
        {
            Vector3 p = grid.CellToWorld(cells[i]);
            Gizmos.DrawSphere(p, r);
        }
    }
}


    void Update()
    {
        if (!painting) return;
        if (grid == null || level == null) return;

        Event e = Event.current;
        if (e == null) return;
    }

    public void StartNewLine()
    {
        if (level == null) return;

        level.lines.Add(new LevelData.LineData());
        currentLineIndex = level.lines.Count - 1;
        painting = true;

        EditorUtility.SetDirty(level);
    }

    public void StopPaint()
    {
        painting = false;
        currentLineIndex = -1;
    }

    public void AddPointAtMouse(Vector2 mousePos)
    {
        if (!painting || currentLineIndex < 0) return;

        Ray ray = HandleUtility.GUIPointToWorldRay(mousePos);
        Plane p = new Plane(Vector3.forward, Vector3.zero);

        if (!p.Raycast(ray, out float d)) return;

        Vector3 world = ray.GetPoint(d);
        Vector2Int cell = grid.WorldToCell(world);

        var cells = level.lines[currentLineIndex].turnCells;
        if (cells.Count == 0 || cells[cells.Count - 1] != cell)
        {
            cells.Add(cell);
            EditorUtility.SetDirty(level);
        }
    }
}
#endif
