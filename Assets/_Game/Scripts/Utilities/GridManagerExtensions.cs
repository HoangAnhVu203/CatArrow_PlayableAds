using UnityEngine;

public static class GridManagerExtensions
{
    /// <summary>
    /// Convert world position -> cell index (x,y).
    /// Cell (0,0) là ô góc dưới-trái theo origin của GridManager.
    /// </summary>
    public static Vector2Int WorldToCell(this GridManager grid, Vector3 world)
    {
        // đưa về toạ độ local so với origin
        float lx = world.x - grid.origin.x;
        float ly = world.y - grid.origin.y;

        // chia theo cellSize và lấy floor
        int x = Mathf.FloorToInt(lx / grid.cellSize);
        int y = Mathf.FloorToInt(ly / grid.cellSize);

        return new Vector2Int(x, y);
    }

    /// <summary>
    /// World position -> cell nhưng clamp vào [0..width-1], [0..height-1]
    /// </summary>
    public static Vector2Int WorldToCellClamped(this GridManager grid, Vector3 world)
    {
        Vector2Int c = grid.WorldToCell(world);
        c.x = Mathf.Clamp(c.x, 0, grid.width - 1);
        c.y = Mathf.Clamp(c.y, 0, grid.height - 1);
        return c;
    }

    /// <summary>
    /// Check world position có nằm trong grid không.
    /// </summary>
    public static bool IsWorldInside(this GridManager grid, Vector3 world)
    {
        Vector2Int c = grid.WorldToCell(world);
        return grid.IsInside(c);
    }

    /// <summary>
    /// Lấy world pos của tâm cell gần nhất (snap).
    /// </summary>
    public static Vector3 SnapWorldToCellCenter(this GridManager grid, Vector3 world)
    {
        Vector2Int c = grid.WorldToCell(world);
        return grid.CellToWorld(c);
    }
}
