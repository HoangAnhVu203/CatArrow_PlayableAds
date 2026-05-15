using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class GridWavyLine : MonoBehaviour
{
	public enum LockedWaveAxis
	{
		Auto,
		WorldX,
		WorldY
	}

	private const float DestroyOutsideBoardCells = 6f;

	[Header("Refs")]
	public GridManager grid;

	public LineRenderer line;

	public EdgeCollider2D hitbox;

	public Transform destroyRoot;

	[Header("Base path in GRID (turn points)")]
	public List<Vector2Int> turnCells = new List<Vector2Int>();

	[Header("Line Look")]
	[Range(0.01f, 1f)]
	public float lineWidth = 0.18f;

	[Range(0f, 12f)]
	public int capVertices = 6;

	[Range(0f, 12f)]
	public int cornerVertices = 6;

	[Header("Wave Params (CELL units)")]
	[Range(0f, 0.45f)]
	public float amplitudeCells = 0.22f;

	[Range(0.5f, 6f)]
	public float wavelengthCells = 2.2f;

	public float phase = 0f;

	[Header("Tail Wave Damp While Moving")]
	public bool dampTailWaveWhileMoving = true;

	[Range(0f, 1f)]
	public float movingTailWaveAmpMul = 0.45f;

	[Range(0.1f, 4f)]
	public float movingTailWaveLengthCells = 1.15f;

	[Header("Sampling")]
	[Range(8f, 80f)]
	public int samplesPerCell = 18;

	[Header("Click Move")]
	public bool moveOnClick = true;

	[Range(0.1f, 20f)]
	public float moveSpeedCellsPerSec = 6f;

	[Range(0.5f, 3f)]
	public float moveSpeedMultiplier = 2f;

	[Header("Move Smoothing")]
	public bool smoothMovement = true;

	[Range(1f, 80f)]
	public float moveAccelerationCellsPerSec2 = 28f;

	[Range(1f, 80f)]
	public float moveDecelerationCellsPerSec2 = 36f;

	[Range(0.05f, 1f)]
	public float minMoveSpeedRatio = 0.2f;

	[Range(0.1f, 4f)]
	public float smoothMoveDistanceCells = 0.9f;

	[Range(1f, 80f)]
	public float returnAccelerationCellsPerSec2 = 42f;

	[Range(1f, 80f)]
	public float returnDecelerationCellsPerSec2 = 48f;

	[Header("Move Mode")]
	public bool moveForever = true;

	[Range(0f, 50f)]
	public float extraOutCells = 6f;

	[Header("Destroy")]
	public bool destroyAfterMove = false;

	[Range(0.1f, 10f)]
	public float destroyDelay = 2f;

	[Header("Head (1 per line)")]
	public Transform headPrefab;

	public Transform head;

	public bool rotateHeadAlongTangent = true;

	public float headForwardOffsetCells = 0f;

	[Header("Head Fade (first N cells)")]
	public bool fadeHead = true;

	[Min(0f)]
	public float fadeHeadCells = 2f;

	[Range(0f, 1f)]
	public float headAlphaMin = 0.15f;

	[Header("Smoothing Corners")]
	[Range(0f, 0.49f)]
	public float cornerRadiusCells = 0.35f;

	[Range(2f, 16f)]
	public int cornerSegments = 8;

	[Header("Uniform Wave (global)")]
	public bool uniformWave = true;

	public float uniformPhase = 0f;

	public LockedWaveAxis lockedAxis = LockedWaveAxis.Auto;

	[Header("Auto Axis Stability")]
	[Range(1f, 2f)]
	public float autoAxisHysteresis = 1.35f;

	[Header("Block Check (prevent move if blocked ahead)")]
	public bool blockIfAhead = true;

	[Tooltip("Layer của các line/collider cần chặn. Nên tạo Layer 'Line' và gán vào đây.")]
	public LayerMask blockMask = -1;

	[Tooltip("Dò trước đầu line bao nhiêu CELL để xem có bị chắn không.")]
	[Range(0.1f, 2f)]
	public float blockProbeCells = 0.75f;

	[Tooltip("Bán kính dò (tỉ lệ theo độ dày line). Tăng nếu vẫn lọt qua nhau.")]
	[Range(0.3f, 1.2f)]
	public float blockRadiusMul = 0.9f;

	[Header("On Collision")]
	public bool returnToStartOnBlock = true;

	[Range(2f, 30f)]
	public float returnSpeedCellsPerSec = 12f;

	[Range(0.01f, 0.5f)]
	public float returnStopEpsCells = 0.02f;

	[Header("Block / Collision")]
	public LayerMask lineLayerMask;

	[Min(0.01f)]
	public float probeAheadCells = 0.35f;

	private float movingOffsetStart;

	private Coroutine moveCR;

	private Coroutine returnCR;

	private float currentMoveSpeed;

	private float currentReturnSpeed;

	private Camera cam;

	private bool isMoving;

	private float movingOffset;

	private float totalLen;

	private List<Vector3> basePts;

	private List<float> cum;

	private bool autoIsVertical;

	private bool endedByBlock;

	private void Awake()
	{
		if (!grid)
		{
			grid = UnityEngine.Object.FindObjectOfType<GridManager>();
		}
		if (!line)
		{
			line = GetComponentInChildren<LineRenderer>(true);
		}
		if (!hitbox)
		{
			hitbox = GetComponentInChildren<EdgeCollider2D>(true);
		}
		if (!destroyRoot)
		{
			destroyRoot = base.transform;
		}
		cam = Camera.main;
		if ((bool)line)
		{
			line.useWorldSpace = true;
		}
		if ((bool)hitbox)
		{
			hitbox.isTrigger = true;
		}
	}

	private void Start()
	{
		if ((bool)grid && (bool)line)
		{
			ApplyLineStyle();
			BakeBasePath();
			BuildHead();
			Rebuild();
		}
	}

	private void Update()
	{
		if (!moveOnClick || isMoving || !grid || !cam || !hitbox)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			TryPick(Input.mousePosition);
		}
		if (Input.touchCount > 0)
		{
			Touch touch = Input.GetTouch(0);
			if (touch.phase == TouchPhase.Began)
			{
				TryPick(touch.position);
			}
		}
	}

	private void BuildHead()
	{
		if (!(headPrefab == null))
		{
			if (head != null)
			{
				UnityEngine.Object.Destroy(head.gameObject);
			}
			head = UnityEngine.Object.Instantiate(headPrefab, base.transform);
		}
	}

	private void ApplyLineStyle()
	{
		if ((bool)line)
		{
			line.startWidth = lineWidth;
			line.endWidth = lineWidth;
			line.numCapVertices = capVertices;
			line.numCornerVertices = cornerVertices;
			line.alignment = LineAlignment.Local;
		}
	}

	private void BakeBasePath()
	{
		if ((bool)grid && turnCells != null && turnCells.Count >= 2)
		{
			basePts = BuildBaseWorld(turnCells);
			if (basePts != null && basePts.Count >= 2)
			{
				cum = BuildCum(basePts);
				totalLen = cum[cum.Count - 1];
				movingOffset = 0f;
				Vector3 d0 = basePts[1] - basePts[0];
				autoIsVertical = Mathf.Abs(d0.y) >= Mathf.Abs(d0.x);
			}
		}
	}

	private void TryPick(Vector2 screenPos)
	{
		Ray ray = cam.ScreenPointToRay(screenPos);
		if (Physics2D.GetRayIntersection(ray, float.PositiveInfinity).collider == hitbox)
		{
			StartMove();
		}
	}

	public void StartMove()
	{
		if (!isMoving && basePts != null && basePts.Count >= 2)
		{
			movingOffsetStart = movingOffset;
			if (moveCR != null)
			{
				StopCoroutine(moveCR);
			}
			if (returnCR != null)
			{
				StopCoroutine(returnCR);
			}
			currentMoveSpeed = 0f;
			moveCR = StartCoroutine(MoveRoutine());
		}
	}

	private IEnumerator MoveRoutine()
	{
		isMoving = true;
		endedByBlock = false;
		float maxSpeed = moveSpeedCellsPerSec * Mathf.Max(0.01f, moveSpeedMultiplier) * grid.cellSize;
		float accel = moveAccelerationCellsPerSec2 * grid.cellSize;
		float decel = moveDecelerationCellsPerSec2 * grid.cellSize;
		float targetDist = totalLen + GetDestroyOutsideBoardDistance();
		while (moveForever || !(movingOffset >= targetDist))
		{
			float desiredSpeed = GetDesiredSpeed(maxSpeed, targetDist - movingOffset);
			if (smoothMovement)
			{
				float changeRate = ((currentMoveSpeed < desiredSpeed) ? accel : decel);
				currentMoveSpeed = Mathf.MoveTowards(currentMoveSpeed, desiredSpeed, changeRate * Time.deltaTime);
			}
			else
			{
				currentMoveSpeed = maxSpeed;
			}
			float step = currentMoveSpeed * Time.deltaTime;
			float nextOffset = (moveForever ? (movingOffset + step) : Mathf.Min(movingOffset + step, targetDist));
			if (blockIfAhead && IsBlockedStep(movingOffset, nextOffset))
			{
				endedByBlock = true;
				movingOffset = Mathf.Max(movingOffset, nextOffset);
				Rebuild();
				if (returnCR != null)
				{
					StopCoroutine(returnCR);
				}
				returnCR = StartCoroutine(ReturnRoutine(movingOffset, movingOffsetStart));
				yield return returnCR;
				isMoving = false;
				currentMoveSpeed = 0f;
				returnCR = null;
				yield break;
			}
			movingOffset = nextOffset;
			Rebuild();
			if (!moveForever && movingOffset >= targetDist)
			{
				break;
			}
			yield return null;
		}
		isMoving = false;
		currentMoveSpeed = 0f;
		if (destroyAfterMove && !endedByBlock)
		{
			yield return new WaitForSeconds(destroyDelay);
			UnityEngine.Object.Destroy(destroyRoot ? destroyRoot.gameObject : base.gameObject);
		}
	}

	private IEnumerator ReturnRoutine(float from, float to)
	{
		float cs = grid.cellSize;
		float maxReturnSpeed = Mathf.Max(0.01f, returnSpeedCellsPerSec) * cs;
		float accel = returnAccelerationCellsPerSec2 * cs;
		float decel = returnDecelerationCellsPerSec2 * cs;
		float eps = Mathf.Max(0.0001f, returnStopEpsCells) * cs;
		movingOffset = from;
		currentReturnSpeed = 0f;
		while (Mathf.Abs(movingOffset - to) > eps)
		{
			if (smoothMovement)
			{
				float desiredSpeed = GetDesiredSpeed(maxReturnSpeed, Mathf.Abs(movingOffset - to));
				float changeRate = ((currentReturnSpeed < desiredSpeed) ? accel : decel);
				currentReturnSpeed = Mathf.MoveTowards(currentReturnSpeed, desiredSpeed, changeRate * Time.deltaTime);
			}
			else
			{
				currentReturnSpeed = maxReturnSpeed;
			}
			movingOffset = Mathf.MoveTowards(movingOffset, to, currentReturnSpeed * Time.deltaTime);
			Rebuild();
			yield return null;
		}
		movingOffset = to;
		currentReturnSpeed = 0f;
		Rebuild();
	}

	private float GetDesiredSpeed(float maxSpeed, float remainingDistance)
	{
		if (!smoothMovement)
		{
			return maxSpeed;
		}
		float easeDistance = Mathf.Max(0.01f, smoothMoveDistanceCells) * ((grid != null) ? grid.cellSize : 1f);
		float minSpeed = Mathf.Max(0.01f, maxSpeed * Mathf.Clamp01(minMoveSpeedRatio));
		float startFactor = Smooth01(movingOffset / easeDistance);
		float endFactor = 1f;
		if (!moveForever)
		{
			endFactor = Smooth01(Mathf.Max(0f, remainingDistance) / easeDistance);
		}
		float speedFactor = Mathf.Min(startFactor, endFactor);
		return Mathf.Lerp(minSpeed, maxSpeed, speedFactor);
	}

	private static float Smooth01(float t)
	{
		t = Mathf.Clamp01(t);
		return t * t * (3f - 2f * t);
	}

	private float TailWaveDampWeight(float s, float cellSize)
	{
		if (!dampTailWaveWhileMoving || !isMoving)
		{
			return 0f;
		}
		float shortLineW = ShortLineTailBoost01(cellSize);
		float baseLen = Mathf.Max(0.01f, movingTailWaveLengthCells) * cellSize;
		float boostedLen = Mathf.Max(baseLen, totalLen * 0.7f);
		float dampLen = Mathf.Lerp(baseLen, boostedLen, shortLineW);
		if (totalLen > 1E-06f)
		{
			dampLen = Mathf.Min(totalLen, dampLen);
		}
		if (s >= dampLen)
		{
			return 0f;
		}
		float x = 1f - s / dampLen;
		return Smooth01(x);
	}

	private float TailWaveAmpMul(float cellSize)
	{
		float ampMul = Mathf.Clamp01(movingTailWaveAmpMul);
		float shortLineW = ShortLineTailBoost01(cellSize);
		return Mathf.Lerp(ampMul, Mathf.Min(ampMul, 0.18f), shortLineW);
	}

	private float ShortLineTailBoost01(float cellSize)
	{
		float shortLenRef = Mathf.Max(0.01f, cellSize) * 4f;
		if (shortLenRef <= 1E-06f)
		{
			return 0f;
		}
		return 1f - Mathf.Clamp01(totalLen / shortLenRef);
	}

	private float GetDestroyOutsideBoardDistance()
	{
		if (!grid)
		{
			return 6f;
		}
		return Mathf.Max(0.1f, 6f) * grid.cellSize;
	}

	private bool IsBlockedAhead()
	{
		if (!grid || basePts == null || basePts.Count < 2)
		{
			return false;
		}
		float sHead = totalLen + movingOffset;
		Vector3 p = PointAtExtended(basePts, cum, sHead);
		Vector3 tan = TangentAtExtended(basePts, cum, sHead);
		Vector2 dir = SnapToCardinal(tan);
		if (dir.sqrMagnitude < 1E-06f)
		{
			return false;
		}
		float dist = Mathf.Max(0.01f, blockProbeCells) * grid.cellSize;
		float radius = Mathf.Max(0.001f, lineWidth * 0.5f * blockRadiusMul);
		RaycastHit2D hit = Physics2D.CircleCast(p, radius, dir, dist, blockMask);
		if (!hit.collider)
		{
			return false;
		}
		if (hit.collider == hitbox)
		{
			return false;
		}
		if (hit.collider.transform.IsChildOf(base.transform))
		{
			return false;
		}
		return true;
	}

	private static Vector2 SnapToCardinal(Vector3 tan)
	{
		float ax = Mathf.Abs(tan.x);
		float ay = Mathf.Abs(tan.y);
		if (ax < 1E-06f && ay < 1E-06f)
		{
			return Vector2.zero;
		}
		if (ax >= ay)
		{
			return (tan.x >= 0f) ? Vector2.right : Vector2.left;
		}
		return (tan.y >= 0f) ? Vector2.up : Vector2.down;
	}

	public void Rebuild()
	{
		if ((bool)grid && (bool)line && basePts != null && basePts.Count >= 2)
		{
			float cellSize = grid.cellSize;
			int sampleCount = Mathf.Max(2, Mathf.CeilToInt(totalLen / cellSize * (float)samplesPerCell));
			float amp = amplitudeCells * cellSize;
			float waveLen = Mathf.Max(0.0001f, wavelengthCells * cellSize);
			float maxAmp = 0.35f * cellSize;
			Vector3[] outPts = new Vector3[sampleCount];
			for (int i = 0; i < sampleCount; i++)
			{
				float t = ((sampleCount == 1) ? 0f : ((float)i / (float)(sampleCount - 1)));
				float s = t * totalLen;
				float s2 = s + movingOffset;
				Vector3 p = PointAtExtended(basePts, cum, s2);
				Vector3 tan = TangentAtExtended(basePts, cum, s2);
				ResolveWaveFrame(p, tan, out var j, out var waveCoord);
				float phi = (uniformWave ? uniformPhase : phase);
				float ampUsed = amp;
				float tailW = TailWaveDampWeight(s, cellSize);
				float tailAmpMul = TailWaveAmpMul(cellSize);
				ampUsed = Mathf.Lerp(ampUsed, ampUsed * tailAmpMul, tailW);
				float w = Mathf.Sin(3.14159265f * 2f / waveLen * waveCoord + phi) * ampUsed;
				w = Mathf.Clamp(w, 0f - maxAmp, maxAmp);
				outPts[i] = p + j * w;
				outPts[i].z = 0f;
			}
			line.positionCount = outPts.Length;
			line.SetPositions(outPts);
			UpdateHeadFadeGradient();
			SyncEdgeCollider(outPts);
			UpdateHead();
		}
	}

	private void ResolveWaveFrame(Vector3 p, Vector3 tan, out Vector3 n, out float waveCoord)
	{
		if (lockedAxis == LockedWaveAxis.WorldX)
		{
			n = Vector3.right;
			waveCoord = p.y;
			return;
		}
		if (lockedAxis == LockedWaveAxis.WorldY)
		{
			n = Vector3.up;
			waveCoord = p.x;
			return;
		}
		float ax = Mathf.Abs(tan.x);
		float ay = Mathf.Abs(tan.y);
		float h = Mathf.Max(1f, autoAxisHysteresis);
		if (!autoIsVertical)
		{
			if (ay > ax * h)
			{
				autoIsVertical = true;
			}
		}
		else if (ax > ay * h)
		{
			autoIsVertical = false;
		}
		if (autoIsVertical)
		{
			n = Vector3.right;
			waveCoord = p.y;
		}
		else
		{
			n = Vector3.up;
			waveCoord = p.x;
		}
	}

	private void UpdateHead()
	{
		if ((bool)head && (bool)grid && basePts != null && basePts.Count >= 2)
		{
			float cellSize = grid.cellSize;
			float waveLen = Mathf.Max(0.0001f, wavelengthCells * cellSize);
			float amp = amplitudeCells * cellSize;
			float maxAmp = 0.35f * cellSize;
			float s2 = totalLen + movingOffset + headForwardOffsetCells * cellSize;
			Vector3 p = PointAtExtended(basePts, cum, s2);
			Vector3 tan = TangentAtExtended(basePts, cum, s2);
			ResolveWaveFrame(p, tan, out var i, out var waveCoord);
			float phi = (uniformWave ? uniformPhase : phase);
			float w = Mathf.Sin(3.14159265f * 2f / waveLen * waveCoord + phi) * amp;
			w = Mathf.Clamp(w, 0f - maxAmp, maxAmp);
			Vector3 pos = p + i * w;
			pos.z = 0f;
			head.position = pos;
			if (rotateHeadAlongTangent)
			{
				float ax = Mathf.Abs(tan.x);
				float ay = Mathf.Abs(tan.y);
				float z = ((ay > ax) ? 90f : 0f);
				head.rotation = Quaternion.Euler(0f, 0f, z);
			}
		}
	}

	private List<Vector3> BuildBaseWorld(List<Vector2Int> turns)
	{
		float cs = grid.cellSize;
		float r = Mathf.Clamp(cornerRadiusCells, 0f, 0.49f) * cs;
		List<Vector2Int> cells = ExpandCellsByStep(turns);
		if (cells.Count < 2)
		{
			return new List<Vector3>();
		}
		List<Vector3> raw = new List<Vector3>(cells.Count);
		for (int i = 0; i < cells.Count; i++)
		{
			Vector3 p = grid.CellToWorld(cells[i]);
			p.z = 0f;
			raw.Add(p);
		}
		raw = RemoveConsecutiveDuplicates(raw);
		if (raw.Count < 2 || r <= 0.0001f || cornerSegments < 2)
		{
			return raw;
		}
		List<Vector3> outPts = new List<Vector3>(raw.Count * 2);
		outPts.Add(raw[0]);
		for (int j = 1; j < raw.Count - 1; j++)
		{
			Vector3 A = raw[j - 1];
			Vector3 B = raw[j];
			Vector3 C = raw[j + 1];
			Vector3 d1 = B - A;
			Vector3 d2 = C - B;
			float len1 = d1.magnitude;
			float len2 = d2.magnitude;
			if (len1 < 1E-06f || len2 < 1E-06f)
			{
				outPts.Add(B);
				continue;
			}
			d1 /= len1;
			d2 /= len2;
			if (Vector3.Dot(d1, d2) > 0.999f)
			{
				outPts.Add(B);
				continue;
			}
			float t = Mathf.Min(r, 0.45f * Mathf.Min(len1, len2));
			Vector3 P = B - d1 * t;
			Vector3 Q = B + d2 * t;
			if ((outPts[outPts.Count - 1] - P).sqrMagnitude > 1E-10f)
			{
				outPts.Add(P);
			}
			for (int s = 1; s <= cornerSegments; s++)
			{
				float u = (float)s / (float)cornerSegments;
				Vector3 pt = (1f - u) * (1f - u) * P + 2f * (1f - u) * u * B + u * u * Q;
				outPts.Add(pt);
			}
		}
		outPts.Add(raw[raw.Count - 1]);
		return RemoveConsecutiveDuplicates(outPts);
	}

	private List<float> BuildCum(List<Vector3> pts)
	{
		List<float> c = new List<float>(pts.Count);
		c.Add(0f);
		float acc = 0f;
		for (int i = 1; i < pts.Count; i++)
		{
			acc += Vector3.Distance(pts[i - 1], pts[i]);
			c.Add(acc);
		}
		return c;
	}

	private Vector3 PointAtExtended(List<Vector3> pts, List<float> c, float dist)
	{
		if (pts == null || pts.Count == 0)
		{
			return Vector3.zero;
		}
		if (dist <= 0f)
		{
			return pts[0];
		}
		float total = c[c.Count - 1];
		if (dist >= total)
		{
			Vector3 last = pts[pts.Count - 1];
			Vector3 prev = pts[pts.Count - 2];
			Vector3 dir = last - prev;
			if (dir.sqrMagnitude < 1E-08f)
			{
				dir = Vector3.up;
			}
			dir.Normalize();
			float extra = dist - total;
			return last + dir * extra;
		}
		int lo = 0;
		int hi = c.Count - 1;
		while (hi - lo > 1)
		{
			int mid = lo + hi >> 1;
			if (c[mid] < dist)
			{
				lo = mid;
			}
			else
			{
				hi = mid;
			}
		}
		float segLen = Mathf.Max(0.0001f, c[hi] - c[lo]);
		float tt = (dist - c[lo]) / segLen;
		return Vector3.Lerp(pts[lo], pts[hi], tt);
	}

	private Vector3 TangentAtExtended(List<Vector3> pts, List<float> c, float dist)
	{
		if (pts == null || pts.Count < 2)
		{
			return Vector3.up;
		}
		if (dist <= 0f)
		{
			Vector3 d2 = pts[1] - pts[0];
			return (d2.sqrMagnitude < 1E-08f) ? Vector3.up : d2.normalized;
		}
		float total = c[c.Count - 1];
		if (dist >= total)
		{
			Vector3 d3 = pts[pts.Count - 1] - pts[pts.Count - 2];
			return (d3.sqrMagnitude < 1E-08f) ? Vector3.up : d3.normalized;
		}
		int lo = 0;
		int hi = c.Count - 1;
		while (hi - lo > 1)
		{
			int mid = lo + hi >> 1;
			if (c[mid] < dist)
			{
				lo = mid;
			}
			else
			{
				hi = mid;
			}
		}
		Vector3 d = pts[hi] - pts[lo];
		if (d.sqrMagnitude < 1E-08f)
		{
			return Vector3.up;
		}
		return d.normalized;
	}

	private void SyncEdgeCollider(Vector3[] worldPts)
	{
		if (!hitbox || worldPts == null || worldPts.Length < 2)
		{
			return;
		}
		int stride = 1;
		int count = Mathf.Max(2, (worldPts.Length + stride - 1) / stride);
		Vector2[] pts = new Vector2[count];
		int j = 0;
		for (int i = 0; i < worldPts.Length; i += stride)
		{
			if (j >= count)
			{
				break;
			}
			Vector3 local2 = hitbox.transform.InverseTransformPoint(worldPts[i]);
			pts[j++] = local2;
		}
		if (j < count)
		{
			Vector3 local = hitbox.transform.InverseTransformPoint(worldPts[worldPts.Length - 1]);
			pts[j++] = local;
		}
		hitbox.points = pts;
		hitbox.edgeRadius = Mathf.Max(0.01f, lineWidth * 0.5f);
		hitbox.isTrigger = true;
	}

	private void UpdateHeadFadeGradient()
	{
		if (fadeHead && (bool)line && (bool)grid)
		{
			float renderedLen = totalLen + movingOffset;
			if (!(renderedLen <= 0.0001f))
			{
				float fadeLen = Mathf.Max(0f, fadeHeadCells) * grid.cellSize;
				float t1 = Mathf.Clamp01(fadeLen / renderedLen);
				Gradient g = new Gradient();
				g.SetKeys(new GradientColorKey[2]
				{
					new GradientColorKey(Color.white, 0f),
					new GradientColorKey(Color.white, 1f)
				}, new GradientAlphaKey[3]
				{
					new GradientAlphaKey(headAlphaMin, 0f),
					new GradientAlphaKey(1f, t1),
					new GradientAlphaKey(1f, 1f)
				});
				line.colorGradient = g;
			}
		}
	}

	private static List<Vector3> RemoveConsecutiveDuplicates(List<Vector3> pts, float eps = 1E-06f)
	{
		if (pts == null || pts.Count == 0)
		{
			return pts;
		}
		float eps2 = eps * eps;
		List<Vector3> clean = new List<Vector3>(pts.Count);
		clean.Add(pts[0]);
		for (int i = 1; i < pts.Count; i++)
		{
			if ((pts[i] - clean[clean.Count - 1]).sqrMagnitude > eps2)
			{
				clean.Add(pts[i]);
			}
		}
		return clean;
	}

	private static List<Vector2Int> ExpandCellsByStep(List<Vector2Int> turns)
	{
		List<Vector2Int> outCells = new List<Vector2Int>();
		if (turns == null || turns.Count == 0)
		{
			return outCells;
		}
		outCells.Add(turns[0]);
		for (int i = 1; i < turns.Count; i++)
		{
			Vector2Int a = turns[i - 1];
			Vector2Int b = turns[i];
			Vector2Int d = b - a;
			int sx = ((d.x != 0) ? ((d.x > 0) ? 1 : (-1)) : 0);
			int sy = ((d.y != 0) ? ((d.y > 0) ? 1 : (-1)) : 0);
			while (a != b)
			{
				if (a.x != b.x)
				{
					a.x += sx;
				}
				else if (a.y != b.y)
				{
					a.y += sy;
				}
				if (outCells[outCells.Count - 1] != a)
				{
					outCells.Add(a);
				}
			}
		}
		return outCells;
	}

	private bool IsBlockedStep(float fromOffset, float toOffset)
	{
		Vector3 p0 = PointAtExtended(basePts, cum, totalLen + fromOffset);
		Vector3 p1 = PointAtExtended(basePts, cum, totalLen + toOffset);
		Vector2 dir = p1 - p0;
		float dist = dir.magnitude;
		if (dist < 1E-06f)
		{
			return false;
		}
		dir /= dist;
		float radius = Mathf.Max(0.01f, lineWidth * 0.55f);
		ContactFilter2D filter = default(ContactFilter2D);
		filter.useLayerMask = true;
		filter.layerMask = lineLayerMask;
		if (filter.layerMask.value == 0)
		{
			filter.layerMask = -1;
		}
		filter.useTriggers = true;
		RaycastHit2D[] hits = new RaycastHit2D[8];
		float probeDist = Mathf.Max(0.01f, probeAheadCells) * ((grid != null) ? grid.cellSize : 1f);
		float castDist = Mathf.Max(dist, dist + probeDist);
		int hitCount = Physics2D.CircleCast(p0, radius, dir, filter, hits, castDist);
		for (int i = 0; i < hitCount; i++)
		{
			RaycastHit2D h = hits[i];
			if ((bool)h.collider && !(h.collider == hitbox))
			{
				return true;
			}
		}
		return false;
	}
}
