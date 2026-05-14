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

	private void Awake()
	{
		if (buildOnAwake)
		{
			Build();
		}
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
		if (!linesRoot)
		{
			linesRoot = base.transform;
		}
		if (clearBeforeBuild)
		{
			ClearSpawned();
		}
		for (int i = 0; i < level.lines.Count; i++)
		{
			LevelData.LineData ld = level.lines[i];
			if (ld != null && ld.turnCells != null && ld.turnCells.Count >= 2)
			{
				GridWavyLineMesh line = Object.Instantiate(linePrefab, linesRoot);
				line.gameObject.SetActive(true);
				line.grid = grid;
				line.turnCells = new List<Vector2Int>(ld.turnCells);
				if (ld.overrideVisual)
				{
					ApplyFromLineData(line, ld);
				}
				else
				{
					LevelData.VisualType vt = level.visualPool[Random.Range(0, level.visualPool.Count)];
					ApplyFromVisualType(line, vt);
				}
				ApplyHeadOffsetByVerticalDirection(line, line.turnCells);
				line.SendMessage("BakeBasePath", SendMessageOptions.DontRequireReceiver);
				line.SendMessage("BuildHead", SendMessageOptions.DontRequireReceiver);
				line.SendMessage("RebuildVisualAndCollider", SendMessageOptions.DontRequireReceiver);
				line.name = (string.IsNullOrWhiteSpace(ld.id) ? $"Line_{i:00}" : ld.id);
			}
		}
	}

	private static void ApplyFromLineData(GridWavyLineMesh line, LevelData.LineData ld)
	{
		line.lineWidth = ld.lineWidth;
		line.roundStartCap = ld.roundStartCap;
		line.startCapSegments = ld.startCapSegments;
		line.amplitudeCells = ld.amplitudeCells;
		line.wavelengthCells = ld.wavelengthCells;
		if (ld.headPrefab != null)
		{
			line.headPrefab = ld.headPrefab;
		}
		line.headForwardOffsetCells = ld.headForwardOffsetCells;
		line.headSideOffsetCells = ld.headSideOffsetCells;
		line.headDownAlongLineCells = ld.headDownAlongLineCells;
		if (ld.material != null)
		{
			ApplyMaterial(line, ld.material);
		}
	}

	private static void ApplyFromVisualType(GridWavyLineMesh line, LevelData.VisualType vt)
	{
		if (vt.headPrefab != null)
		{
			line.headPrefab = vt.headPrefab;
		}
		line.headForwardOffsetCells = vt.headForwardOffsetCells;
		line.headSideOffsetCells = vt.headSideOffsetCells;
		line.headDownAlongLineCells = vt.headDownAlongLineCells;
		if (vt.material != null)
		{
			ApplyMaterial(line, vt.material);
		}
	}

	private static void ApplyMaterial(GridWavyLineMesh line, Material mat)
	{
		line.material = mat;
		if (line.meshRenderer != null)
		{
			line.meshRenderer.sharedMaterial = mat;
			return;
		}
		MeshRenderer mr = line.GetComponent<MeshRenderer>();
		if (mr != null)
		{
			mr.sharedMaterial = mat;
		}
	}

	private static void ApplyHeadOffsetByVerticalDirection(GridWavyLineMesh line, List<Vector2Int> turnCells)
	{
		if (!(line == null) && turnCells != null && turnCells.Count >= 2)
		{
			Vector2Int a = turnCells[turnCells.Count - 2];
			Vector2Int b = turnCells[turnCells.Count - 1];
			Vector2Int d = b - a;
			if (d.y > 0)
			{
				ApplyUp(line);
			}
			else if (d.y < 0)
			{
				ApplyDown(line);
			}
		}
	}

	private static void ApplyUp(GridWavyLineMesh line)
	{
		line.headForwardOffsetCells = 0.3f;
		line.headDownAlongLineCells = 0.35f;
	}

	private static void ApplyDown(GridWavyLineMesh line)
	{
		line.headForwardOffsetCells = -0.3f;
		line.headDownAlongLineCells = -0.35f;
	}

	[ContextMenu("Clear Spawned")]
	public void ClearSpawned()
	{
		if (!linesRoot)
		{
			linesRoot = base.transform;
		}
		for (int i = linesRoot.childCount - 1; i >= 0; i--)
		{
			Object.Destroy(linesRoot.GetChild(i).gameObject);
		}
	}
}
