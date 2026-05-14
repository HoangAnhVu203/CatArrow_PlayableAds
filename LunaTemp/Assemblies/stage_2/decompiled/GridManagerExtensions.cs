using UnityEngine;

public static class GridManagerExtensions
{
	public static Vector2Int WorldToCell(this GridManager grid, Vector3 world)
	{
		float lx = world.x - grid.origin.x;
		float ly = world.y - grid.origin.y;
		int x = Mathf.FloorToInt(lx / grid.cellSize);
		int y = Mathf.FloorToInt(ly / grid.cellSize);
		return new Vector2Int(x, y);
	}

	public static Vector2Int WorldToCellClamped(this GridManager grid, Vector3 world)
	{
		Vector2Int c = grid.WorldToCell(world);
		c.x = Mathf.Clamp(c.x, 0, grid.width - 1);
		c.y = Mathf.Clamp(c.y, 0, grid.height - 1);
		return c;
	}

	public static bool IsWorldInside(this GridManager grid, Vector3 world)
	{
		Vector2Int c = grid.WorldToCell(world);
		return grid.IsInside(c);
	}

	public static Vector3 SnapWorldToCellCenter(this GridManager grid, Vector3 world)
	{
		Vector2Int c = grid.WorldToCell(world);
		return grid.CellToWorld(c);
	}
}
