using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridManager : MonoBehaviour
{
	private class DotAnimData
	{
		public Transform transform;

		public Vector3 baseScale;

		public Vector3 finalScale;

		public float distanceToCenter;

		public float delay;
	}

	[Header("Grid")]
	public int width = 3;

	public int height = 3;

	public float cellSize = 1f;

	public Vector2 origin = new Vector2(-1f, -1f);

	[Header("Visual Grid")]
	public bool drawGizmos = true;

	public bool drawRuntimeGrid = true;

	public float lineWidth = 0.03f;

	public int gridSortingOrder = 0;

	public Material lineMaterial;

	[Header("Runtime Grid Dots")]
	public bool runtimeDotsOnly = true;

	public float dotSize = 0.08f;

	public Sprite dotSprite;

	public int dotSortingOrder = -1;

	public Color dotColor = Color.grey;

	[Header("Runtime Background")]
	public bool drawRuntimeBackground = true;

	public Color runtimeBackgroundColor = Color.white;

	public float runtimeBackgroundPaddingCells = 20f;

	public int runtimeBackgroundSortingOrder = -20;

	[Header("Win Dot Animation")]
	[SerializeField]
	private float winDotTargetCellFill = 0.82f;

	[SerializeField]
	private float winDotScaleDuration = 0.18f;

	[SerializeField]
	private float winDotWaveDuration = 0.45f;

	[SerializeField]
	private AnimationCurve winDotScaleCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private readonly Dictionary<Vector2Int, MonoBehaviour> occupied = new Dictionary<Vector2Int, MonoBehaviour>();

	private readonly List<LineRenderer> runtimeLines = new List<LineRenderer>();

	private readonly List<GameObject> runtimeDots = new List<GameObject>();

	private GameObject runtimeBackground;

	private Coroutine winDotAnimCR;

	private static Sprite runtimeSquareSprite;

	public Vector3 CellToWorld(Vector2Int cell)
	{
		return new Vector3(origin.x + ((float)cell.x + 0.5f) * cellSize, origin.y + ((float)cell.y + 0.5f) * cellSize, 0f);
	}

	public Vector3 CellCornerToWorld(int x, int y)
	{
		return new Vector3(origin.x + (float)x * cellSize, origin.y + (float)y * cellSize, 0f);
	}

	public bool IsInside(Vector2Int cell)
	{
		return cell.x >= 0 && cell.x < width && cell.y >= 0 && cell.y < height;
	}

	public bool IsOccupied(Vector2Int cell)
	{
		return occupied.ContainsKey(cell);
	}

	public MonoBehaviour GetOccupier(Vector2Int cell)
	{
		occupied.TryGetValue(cell, out var p);
		return p;
	}

	public void RegisterPiece(MonoBehaviour piece, List<Vector2Int> cells)
	{
		if (piece == null || cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			Vector2Int c = cells[i];
			if (IsInside(c))
			{
				occupied[c] = piece;
			}
		}
	}

	public void UnregisterPiece(MonoBehaviour piece, List<Vector2Int> cells)
	{
		if (piece == null || cells == null)
		{
			return;
		}
		for (int i = 0; i < cells.Count; i++)
		{
			Vector2Int c = cells[i];
			if (IsInside(c) && occupied.TryGetValue(c, out var cur) && cur == piece)
			{
				occupied.Remove(c);
			}
		}
	}

	public bool IsBlocked(Vector2Int cell, MonoBehaviour requester)
	{
		if (!IsInside(cell))
		{
			return false;
		}
		if (!occupied.TryGetValue(cell, out var occ))
		{
			return false;
		}
		return occ != null && occ != requester;
	}

	public void BuildFromScene()
	{
		occupied.Clear();
		ArrowLinePiece[] linePieces = Object.FindObjectsOfType<ArrowLinePiece>();
		ArrowLinePiece[] array = linePieces;
		foreach (ArrowLinePiece lp in array)
		{
			lp.BindGridAndRegister(this);
		}
	}

	private void Start()
	{
		BuildFromScene();
		BuildRuntimeBackground();
		if (drawRuntimeGrid)
		{
			if (runtimeDotsOnly)
			{
				BuildRuntimeDots();
			}
			else
			{
				BuildRuntimeGrid();
			}
		}
	}

	private void BuildRuntimeBackground()
	{
		ClearRuntimeBackground();
		if (drawRuntimeBackground)
		{
			float padding = Mathf.Max(0f, runtimeBackgroundPaddingCells) * cellSize;
			float bgWidth = Mathf.Max(0.01f, (float)width * cellSize + padding * 2f);
			float bgHeight = Mathf.Max(0.01f, (float)height * cellSize + padding * 2f);
			runtimeBackground = new GameObject("RuntimeWhiteBackground");
			runtimeBackground.transform.SetParent(base.transform, true);
			runtimeBackground.transform.position = GetBoardCenterWorld();
			runtimeBackground.transform.localScale = new Vector3(bgWidth, bgHeight, 1f);
			SpriteRenderer sr = runtimeBackground.AddComponent<SpriteRenderer>();
			sr.sprite = GetRuntimeSquareSprite();
			sr.color = runtimeBackgroundColor;
			sr.sortingOrder = runtimeBackgroundSortingOrder;
		}
	}

	private void ClearRuntimeBackground()
	{
		if (runtimeBackground != null)
		{
			Object.Destroy(runtimeBackground);
		}
		runtimeBackground = null;
	}

	private static Sprite GetRuntimeSquareSprite()
	{
		if (runtimeSquareSprite != null)
		{
			return runtimeSquareSprite;
		}
		Texture2D tex = new Texture2D(1, 1, TextureFormat.ARGB32, false);
		tex.filterMode = FilterMode.Point;
		tex.wrapMode = TextureWrapMode.Clamp;
		tex.SetPixel(0, 0, Color.white);
		tex.Apply();
		runtimeSquareSprite = Sprite.Create(tex, new Rect(0f, 0f, 1f, 1f), new Vector2(0.5f, 0.5f), 1f);
		return runtimeSquareSprite;
	}

	private void BuildRuntimeGrid()
	{
		ClearRuntimeGrid();
		Material mat = lineMaterial;
		if (mat == null)
		{
			mat = new Material(Shader.Find("Sprites/Default"));
		}
		for (int x = 0; x <= width; x++)
		{
			Vector3 a = CellCornerToWorld(x, 0);
			Vector3 b = CellCornerToWorld(x, height);
			runtimeLines.Add(CreateLine($"GridLine_V_{x}", a, b, mat));
		}
		for (int y = 0; y <= height; y++)
		{
			Vector3 a2 = CellCornerToWorld(0, y);
			Vector3 b2 = CellCornerToWorld(width, y);
			runtimeLines.Add(CreateLine($"GridLine_H_{y}", a2, b2, mat));
		}
	}

	private LineRenderer CreateLine(string name, Vector3 a, Vector3 b, Material mat)
	{
		GameObject go = new GameObject(name);
		go.transform.SetParent(base.transform, false);
		LineRenderer lr = go.AddComponent<LineRenderer>();
		lr.material = mat;
		lr.positionCount = 2;
		lr.SetPosition(0, a);
		lr.SetPosition(1, b);
		lr.startWidth = lineWidth;
		lr.endWidth = lineWidth;
		lr.useWorldSpace = true;
		lr.sortingOrder = gridSortingOrder;
		return lr;
	}

	private void ClearRuntimeGrid()
	{
		for (int i = 0; i < runtimeLines.Count; i++)
		{
			if (runtimeLines[i] != null)
			{
				Object.Destroy(runtimeLines[i].gameObject);
			}
		}
		runtimeLines.Clear();
		ClearRuntimeDots();
	}

	private void OnDrawGizmos()
	{
		if (drawGizmos)
		{
			Gizmos.color = Color.white;
			for (int x = 0; x <= width; x++)
			{
				Vector3 a = new Vector3(origin.x + (float)x * cellSize, origin.y, 0f);
				Vector3 b = new Vector3(origin.x + (float)x * cellSize, origin.y + (float)height * cellSize, 0f);
				Gizmos.DrawLine(a, b);
			}
			for (int y = 0; y <= height; y++)
			{
				Vector3 a2 = new Vector3(origin.x, origin.y + (float)y * cellSize, 0f);
				Vector3 b2 = new Vector3(origin.x + (float)width * cellSize, origin.y + (float)y * cellSize, 0f);
				Gizmos.DrawLine(a2, b2);
			}
		}
	}

	private void BuildRuntimeDots()
	{
		ClearRuntimeGrid();
		ClearRuntimeDots();
		Sprite spriteToUse = ((dotSprite != null) ? dotSprite : GenerateCircleSprite());
		for (int x = 0; x < width; x++)
		{
			for (int y = 0; y < height; y++)
			{
				Vector3 p = CellToWorld(new Vector2Int(x, y));
				GameObject go = new GameObject($"GridDot_{x}_{y}");
				go.transform.SetParent(base.transform, false);
				go.transform.position = p;
				SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
				sr.sprite = spriteToUse;
				sr.color = dotColor;
				sr.sortingOrder = dotSortingOrder;
				go.transform.localScale = Vector3.one * dotSize;
				runtimeDots.Add(go);
			}
		}
	}

	public IEnumerator PlayWinDotWave(Color? overrideColor = null)
	{
		if (winDotAnimCR != null)
		{
			StopCoroutine(winDotAnimCR);
			winDotAnimCR = null;
			ResetAllDotScales();
		}
		if (runtimeDots.Count != 0)
		{
			ApplyDotColor(overrideColor ?? dotColor);
			winDotAnimCR = StartCoroutine(PlayWinDotWaveCR());
			yield return winDotAnimCR;
			winDotAnimCR = null;
		}
	}

	private void ClearRuntimeDots()
	{
		if (winDotAnimCR != null)
		{
			StopCoroutine(winDotAnimCR);
			winDotAnimCR = null;
		}
		for (int i = 0; i < runtimeDots.Count; i++)
		{
			if (runtimeDots[i] != null)
			{
				Object.Destroy(runtimeDots[i]);
			}
		}
		runtimeDots.Clear();
	}

	private IEnumerator PlayWinDotWaveCR()
	{
		List<DotAnimData> dots = CollectDotAnimData();
		if (dots.Count == 0)
		{
			yield break;
		}
		Vector3 boardCenter = GetBoardCenterWorld();
		float maxDistance = 0f;
		for (int i = 0; i < dots.Count; i++)
		{
			dots[i].distanceToCenter = Vector3.Distance(dots[i].transform.position, boardCenter);
			if (dots[i].distanceToCenter > maxDistance)
			{
				maxDistance = dots[i].distanceToCenter;
			}
		}
		for (int l = 0; l < dots.Count; l++)
		{
			float normalized = ((maxDistance > 0.0001f) ? (dots[l].distanceToCenter / maxDistance) : 0f);
			dots[l].delay = normalized * Mathf.Max(0f, winDotWaveDuration);
		}
		dots.Sort((DotAnimData a, DotAnimData b) => a.delay.CompareTo(b.delay));
		float elapsed = 0f;
		float totalDuration = Mathf.Max(0.01f, winDotWaveDuration + winDotScaleDuration);
		while (elapsed < totalDuration)
		{
			elapsed += Time.deltaTime;
			for (int j = 0; j < dots.Count; j++)
			{
				if (dots[j].transform == null)
				{
					continue;
				}
				float localTime = elapsed - dots[j].delay;
				Vector3 targetScale = dots[j].baseScale;
				if (localTime >= 0f)
				{
					if (localTime >= winDotScaleDuration)
					{
						targetScale = dots[j].finalScale;
					}
					else
					{
						float t = localTime / Mathf.Max(0.0001f, winDotScaleDuration);
						float curveT = ((winDotScaleCurve != null) ? winDotScaleCurve.Evaluate(t) : t);
						targetScale = Vector3.LerpUnclamped(dots[j].baseScale, dots[j].finalScale, curveT);
					}
				}
				dots[j].transform.localScale = targetScale;
			}
			yield return null;
		}
		for (int k = 0; k < dots.Count; k++)
		{
			if (!(dots[k].transform == null))
			{
				dots[k].transform.localScale = dots[k].finalScale;
			}
		}
	}

	private List<DotAnimData> CollectDotAnimData()
	{
		List<DotAnimData> dots = new List<DotAnimData>(runtimeDots.Count);
		float finalDotSize = Mathf.Max(dotSize, cellSize * winDotTargetCellFill);
		for (int i = 0; i < runtimeDots.Count; i++)
		{
			GameObject dot = runtimeDots[i];
			if (!(dot == null))
			{
				dots.Add(new DotAnimData
				{
					transform = dot.transform,
					baseScale = Vector3.one * dotSize,
					finalScale = Vector3.one * finalDotSize
				});
			}
		}
		return dots;
	}

	private void ResetAllDotScales()
	{
		Vector3 baseScale = Vector3.one * dotSize;
		for (int i = 0; i < runtimeDots.Count; i++)
		{
			if (!(runtimeDots[i] == null))
			{
				runtimeDots[i].transform.localScale = baseScale;
			}
		}
	}

	private void ApplyDotColor(Color color)
	{
		for (int i = 0; i < runtimeDots.Count; i++)
		{
			if (!(runtimeDots[i] == null))
			{
				SpriteRenderer sr = runtimeDots[i].GetComponent<SpriteRenderer>();
				if (sr != null)
				{
					sr.color = color;
				}
			}
		}
	}

	private Vector3 GetBoardCenterWorld()
	{
		return new Vector3(origin.x + (float)width * cellSize * 0.5f, origin.y + (float)height * cellSize * 0.5f, 0f);
	}

	private Sprite GenerateCircleSprite(int size = 64)
	{
		Texture2D tex = new Texture2D(size, size, TextureFormat.ARGB32, false);
		tex.filterMode = FilterMode.Bilinear;
		tex.wrapMode = TextureWrapMode.Clamp;
		Color clear = new Color(1f, 1f, 1f, 0f);
		Color white = Color.white;
		float r = (float)(size - 1) * 0.5f;
		float r2 = r * r;
		Vector2 c = new Vector2(r, r);
		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float dx = (float)x - c.x;
				float dy = (float)y - c.y;
				float d2 = dx * dx + dy * dy;
				tex.SetPixel(x, y, (d2 <= r2) ? white : clear);
			}
		}
		tex.Apply();
		return Sprite.Create(tex, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), size);
	}
}
