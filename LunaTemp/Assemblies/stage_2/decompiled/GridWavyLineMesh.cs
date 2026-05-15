using System;
using System.Collections;
using System.Collections.Generic;
using Spine.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

[DisallowMultipleComponent]
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class GridWavyLineMesh : MonoBehaviour
{
	[Header("Refs")]
	public GridManager grid;

	public MeshFilter meshFilter;

	public MeshRenderer meshRenderer;

	public PolygonCollider2D poly;

	public Transform destroyRoot;

	[Header("Head (Spine at end)")]
	public SkeletonAnimation headPrefab;

	public SkeletonAnimation head;

	[SerializeField]
	public float headForwardOffsetCells = 0f;

	[SerializeField]
	public float headSideOffsetCells = 0f;

	public bool rotateHeadAlongDirection = true;

	[SerializeField]
	public float headYOffsetWorld = -0.2f;

	public float headDownAlongLineCells = 0.25f;

	[Header("Caps")]
	public bool roundStartCap = true;

	[Range(2f, 24f)]
	public int startCapSegments = 10;

	[Range(0.2f, 2f)]
	public float startCapRadiusMul = 1f;

	[Header("Base path in GRID (turn points)")]
	public List<Vector2Int> turnCells = new List<Vector2Int>();

	[Header("Visual")]
	[Range(0.02f, 1f)]
	public float lineWidth = 0.18f;

	public Material material;

	[Header("Blocked Outline")]
	public bool showBlockedOutline = true;

	[Range(0.01f, 0.4f)]
	private float blockedOutlineExtraWidth = 0.04f;

	private Color blockedOutlineColor = new Color(48f / 85f, 0.38039216f, 11f / 51f, 1f);

	[Header("Start Fade (vertex alpha)")]
	public bool startFade = true;

	[Range(0f, 5f)]
	public float fadeStartLengthCells = 1.2f;

	[Range(0f, 1f)]
	public float fadeStartAlpha = 0.15f;

	[Range(0.2f, 4f)]
	public float fadeCurve = 1.6f;

	[Header("Wave Params (CELL units)")]
	[Range(0f, 0.45f)]
	public float amplitudeCells = 0.22f;

	[Range(0.5f, 6f)]
	public float wavelengthCells = 2.2f;

	public float phase = 0f;

	[Header("Uniform Wave (global)")]
	public bool uniformWave = true;

	public float uniformPhase = 0f;

	[Header("Sampling")]
	[Range(6f, 80f)]
	public int samplesPerCell = 18;

	[Header("Smoothing Corners (base path)")]
	[Range(0f, 0.49f)]
	public float cornerRadiusCells = 0.35f;

	[Range(2f, 16f)]
	public int cornerSegments = 10;

	[Header("Corner Protection (anti-broken corners)")]
	[Range(0f, 2.5f)]
	public float cornerProtectCells = 1.05f;

	[Range(0.05f, 1f)]
	public float cornerProtectCurve = 0.35f;

	[Header("Wave Quality")]
	[Range(0f, 6f)]
	public int waveSmoothIters = 2;

	[Range(0f, 1f)]
	public float cornerAmpMul = 0.25f;

	[Range(0.5f, 6f)]
	public float cornerSharpness = 2f;

	[Header("Tail Wave Damp While Moving")]
	public bool dampTailWaveWhileMoving = true;

	[Range(0f, 1f)]
	public float movingTailWaveAmpMul = 0.45f;

	[Range(0.1f, 4f)]
	public float movingTailWaveLengthCells = 1.15f;

	[Header("Click Move")]
	public bool moveOnClick = true;

	[Range(0.1f, 20f)]
	public float moveSpeedCellsPerSec = 6f;

	[Range(0.5f, 3f)]
	public float moveSpeedMultiplier = 2f;

	[Header("Tap Gesture")]
	[SerializeField]
	private float tapMaxDuration = 0.2f;

	[SerializeField]
	private float tapMaxMovePx = 12f;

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

	[Header("Block Check (prevent move if blocked ahead)")]
	public bool blockIfAhead = true;

	public LayerMask lineLayerMask = -1;

	[Range(0.05f, 2f)]
	public float probeAheadCells = 0.35f;

	[Range(0.2f, 1.5f)]
	public float probeRadiusMul = 0.75f;

	[Header("On Collision")]
	public bool returnToStartOnBlock = true;

	[Range(2f, 30f)]
	public float returnSpeedCellsPerSec = 12f;

	[Range(0.01f, 0.5f)]
	public float returnStopEpsCells = 0.02f;

	[Header("Head Rotation Fix")]
	public float headAngleOffset = 0f;

	public bool flipHeadWhenLeft = true;

	public bool spineFacesLeftByDefault = false;

	[Header("Performance (no gameplay change)")]
	[Tooltip("Giới hạn số sample tối đa để tránh line quá dài -> quá nặng.")]
	[Range(64f, 1000f)]
	public int maxSampleCount = 360;

	[Tooltip("Trong lúc line đang move, chỉ rebuild collider theo tần suất này (Hz). Visual vẫn update mỗi frame.")]
	[Range(1f, 60f)]
	public float colliderRebuildHzWhileMoving = 12f;

	[Tooltip("Trong lúc move, chỉ kiểm tra block theo tần suất này (Hz) thay vì mỗi frame.")]
	[Range(1f, 60f)]
	public float blockCheckHzWhileMoving = 20f;

	private Camera cam;

	private Mesh mesh;

	private Vector3[] verts;

	private Vector2[] uvs;

	private int[] tris;

	private Color32[] colors;

	private Mesh outlineMesh;

	private MeshFilter outlineMeshFilter;

	private MeshRenderer outlineMeshRenderer;

	private Material outlineMaterialInstance;

	private Vector3[] outlineVerts;

	private Vector2[] outlineUvs;

	private int[] outlineTris;

	private Color32[] outlineColors;

	private bool blockedOutlineActive;

	private int _hintSortBackup;

	private bool _hinted;

	private int _hintHeadSortBackup;

	private Renderer _headRenderer;

	private bool _animLock;

	private float _animLockUntil;

	private Coroutine _handleAnimCR;

	private bool blockedPenaltyConsumed = false;

	private List<Vector3> basePtsLocal;

	private List<float> cum;

	private float totalLen;

	private List<float> cornerS;

	private float movingOffset;

	private float movingOffsetStart;

	private float currentMoveSpeed;

	private float currentReturnSpeed;

	private bool isMoving;

	private bool endedByBlock;

	private bool tapCandidate;

	private Vector2 tapStartScreenPos;

	private float tapStartTime;

	private Coroutine moveCR;

	private Coroutine returnCR;

	private float[] cumLen;

	private float[] waveArr;

	private Vector2[] tangents;

	private Vector2[] normals;

	private Vector3[] _centerWorldBuf;

	private Vector3[] _centerLocalBuf;

	private int _bufN;

	private static RaycastHit2D[] _hitsBuf = new RaycastHit2D[32];

	private float _nextColliderRebuildTime = 0f;

	private float _nextBlockCheckTime = 0f;

	private Vector3 headForwardAxisW = Vector3.right;

	private Vector3 headSideAxisW = Vector3.up;

	private bool headAxisReady = false;

	private bool registeredToGM = false;

	private static readonly List<RaycastResult> _uiHits = new List<RaycastResult>(32);

	private const float DestroyOutsideBoardCells = 6f;

	public bool IsMoving => isMoving;

	public Color VisualColor => GetVisualColor();

	private void Awake()
	{
		if (!grid)
		{
			grid = UnityEngine.Object.FindObjectOfType<GridManager>();
		}
		if (!meshFilter)
		{
			meshFilter = GetComponent<MeshFilter>();
		}
		if (!meshRenderer)
		{
			meshRenderer = GetComponent<MeshRenderer>();
		}
		if (!destroyRoot)
		{
			destroyRoot = base.transform;
		}
		poly = GetComponent<PolygonCollider2D>();
		if (!poly)
		{
			poly = base.gameObject.AddComponent<PolygonCollider2D>();
		}
		poly.isTrigger = true;
		cam = Camera.main;
		if (!mesh)
		{
			mesh = new Mesh();
			mesh.name = "GridWavyLineMesh";
			mesh.MarkDynamic();
			meshFilter.sharedMesh = mesh;
		}
		if ((bool)material)
		{
			meshRenderer.sharedMaterial = material;
		}
		EnsureOutlineVisualObjects();
		SetBlockedOutline(false);
	}

	private void OnEnable()
	{
		if (!registeredToGM && Singleton<GameManager>.Instance != null)
		{
			Singleton<GameManager>.Instance.RegisterLine();
			registeredToGM = true;
		}
	}

	private void Start()
	{
		if ((bool)grid)
		{
			BakeBasePath();
			BuildHead();
			RebuildVisualAndCollider();
		}
	}

	private void Update()
	{
		if (moveOnClick && !isMoving && (bool)grid && (bool)cam && !IsPointerBlockedByUI())
		{
			if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
			{
				HandleTapGesture(Input.GetMouseButtonDown(0), Input.GetMouseButton(0), Input.GetMouseButtonUp(0), Input.mousePosition);
			}
			if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				HandleTapGesture(touch.phase == TouchPhase.Began, touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary, touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled, touch.position);
			}
		}
	}

	private void HandleTapGesture(bool wasPressedThisFrame, bool isPressed, bool wasReleasedThisFrame, Vector2 screenPos)
	{
		if (wasPressedThisFrame)
		{
			tapCandidate = IsPointerOverSelf(screenPos);
			tapStartScreenPos = screenPos;
			tapStartTime = Time.unscaledTime;
		}
		if (tapCandidate && isPressed)
		{
			if (Time.unscaledTime - tapStartTime > tapMaxDuration)
			{
				tapCandidate = false;
			}
			else if ((screenPos - tapStartScreenPos).sqrMagnitude > tapMaxMovePx * tapMaxMovePx)
			{
				tapCandidate = false;
			}
		}
		if (wasReleasedThisFrame)
		{
			bool shouldPick = tapCandidate && Time.unscaledTime - tapStartTime <= tapMaxDuration && (screenPos - tapStartScreenPos).sqrMagnitude <= tapMaxMovePx * tapMaxMovePx;
			tapCandidate = false;
			if (shouldPick)
			{
				TryPick(screenPos);
			}
		}
	}

	private bool IsPointerBlockedByUI()
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		if (Input.mousePresent)
		{
			Vector2 pos = Input.mousePosition;
			return IsUIHit(pos);
		}
		if (Input.touchCount > 0)
		{
			Vector2 pos2 = Input.GetTouch(0).position;
			return IsUIHit(pos2);
		}
		return false;
	}

	private bool IsUIHit(Vector2 screenPos)
	{
		PointerEventData ped = new PointerEventData(EventSystem.current);
		ped.position = screenPos;
		_uiHits.Clear();
		EventSystem.current.RaycastAll(ped, _uiHits);
		return _uiHits.Count > 0;
	}

	private void OnDisable()
	{
		if (registeredToGM && Singleton<GameManager>.Instance != null)
		{
			Singleton<GameManager>.Instance.UnregisterLine();
			registeredToGM = false;
		}
	}

	private void OnDestroy()
	{
		if (outlineMaterialInstance != null)
		{
			UnityEngine.Object.Destroy(outlineMaterialInstance);
		}
		if (outlineMesh != null)
		{
			UnityEngine.Object.Destroy(outlineMesh);
		}
	}

	private void BuildHead()
	{
		if ((bool)headPrefab)
		{
			if ((bool)head)
			{
				UnityEngine.Object.Destroy(head.gameObject);
			}
			head = UnityEngine.Object.Instantiate(headPrefab, base.transform);
			_headRenderer = ((head != null) ? head.GetComponent<Renderer>() : null);
		}
	}

	private void UpdateHeadAtEnd_NoWave()
	{
		if (!head || !grid || basePtsLocal == null || basePtsLocal.Count < 2)
		{
			return;
		}
		if (!headAxisReady)
		{
			CacheHeadAxesFromLastSegment();
		}
		float cs = grid.cellSize;
		float sEnd = totalLen + movingOffset;
		Vector3 pL = PointAtExtended(basePtsLocal, cum, sEnd);
		Vector3 p = base.transform.TransformPoint(pL);
		p.z = 0f;
		p += headForwardAxisW * (headForwardOffsetCells * cs);
		p += headSideAxisW * (headSideOffsetCells * cs);
		p += headSideAxisW * (headDownAlongLineCells * cs);
		p.y += headYOffsetWorld;
		p.z = 0f;
		Transform ht = head.transform;
		ht.position = p;
		if (!rotateHeadAlongDirection)
		{
			return;
		}
		Vector3 f = headForwardAxisW.normalized;
		bool goingLeft = f.x < -0.001f;
		if (flipHeadWhenLeft && Mathf.Abs(f.x) > Mathf.Abs(f.y))
		{
			float angle2 = Mathf.Atan2(f.y, f.x) * 57.29578f;
			angle2 = 0f;
			ht.rotation = Quaternion.Euler(0f, 0f, angle2 + headAngleOffset);
			float sx2 = Mathf.Abs(head.Skeleton.ScaleX);
			bool needFlip = goingLeft;
			if (spineFacesLeftByDefault)
			{
				needFlip = !needFlip;
			}
			head.Skeleton.ScaleX = (needFlip ? (0f - sx2) : sx2);
		}
		else
		{
			float angle = Mathf.Atan2(f.y, f.x) * 57.29578f;
			if (spineFacesLeftByDefault)
			{
				angle += 180f;
			}
			ht.rotation = Quaternion.Euler(0f, 0f, angle + headAngleOffset);
			float sx = Mathf.Abs(head.Skeleton.ScaleX);
			head.Skeleton.ScaleX = sx;
		}
	}

	private void TryPick(Vector2 screenPos)
	{
		if (IsPointerBlockedByUI() || (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.CurrentState != 0) || !IsPointerOverSelf(screenPos))
		{
			return;
		}
		if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.EraseMode)
		{
			Singleton<AudioManager>.Instance.PlaySoundClickLine();
			Singleton<GameManager>.Instance.NotifyEraseConsumed();
			Singleton<GameManager>.Instance.SetEraseMode(false);
			EraseSelf();
			return;
		}
		if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.ShowPathMode)
		{
			Singleton<GameManager>.Instance.SetShowPathMode(false);
		}
		if (Singleton<GameManager>.Instance != null && Singleton<GameManager>.Instance.HintMode)
		{
			if (!_hinted)
			{
				return;
			}
			Singleton<GameManager>.Instance.NotifyHintTargetConsumed(this);
			Singleton<GameManager>.Instance.SetHintMode(false);
		}
		Singleton<AudioManager>.Instance.PlaySoundClickLine();
		SetBlockedOutline(false);
		SetBaseAnimSafe("idle2", true);
		if (basePtsLocal == null || basePtsLocal.Count < 2)
		{
			OnBlockedNowOrDuringMove();
		}
		else
		{
			StartMove();
		}
	}

	private bool IsPointerOverSelf(Vector2 screenPos)
	{
		if (!grid || !cam || !poly)
		{
			return false;
		}
		Ray ray = cam.ScreenPointToRay(screenPos);
		return Physics2D.GetRayIntersection(ray, float.PositiveInfinity).collider == poly;
	}

	public void StartMove()
	{
		if (!isMoving && basePtsLocal != null && basePtsLocal.Count >= 2)
		{
			movingOffsetStart = movingOffset;
			SetBlockedOutline(false);
			DisableCollider();
			if (Singleton<GameManager>.Instance != null)
			{
				Singleton<GameManager>.Instance.NotifyLineStartMove(this);
			}
			if (moveCR != null)
			{
				StopCoroutine(moveCR);
			}
			if (returnCR != null)
			{
				StopCoroutine(returnCR);
			}
			_nextColliderRebuildTime = 0f;
			_nextBlockCheckTime = 0f;
			currentMoveSpeed = 0f;
			moveCR = StartCoroutine(MoveRoutine());
		}
	}

	private Color GetVisualColor()
	{
		Material mat = null;
		if (meshRenderer != null)
		{
			mat = meshRenderer.sharedMaterial;
		}
		if (mat == null)
		{
			mat = material;
		}
		if (mat != null)
		{
			if (mat.HasProperty("_BaseColor"))
			{
				return mat.GetColor("_BaseColor");
			}
			if (mat.HasProperty("_Color"))
			{
				return mat.GetColor("_Color");
			}
			return mat.color;
		}
		return Color.white;
	}

	private IEnumerator MoveRoutine()
	{
		isMoving = true;
		if (!destroyAfterMove)
		{
			EnableCollider();
		}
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
				yield return HandleBlockedMove(nextOffset);
				yield break;
			}
			movingOffset = nextOffset;
			RebuildVisualOnly_Internal();
			if (!destroyAfterMove && poly != null && poly.enabled && Time.time >= _nextColliderRebuildTime)
			{
				float hz = Mathf.Max(1f, colliderRebuildHzWhileMoving);
				_nextColliderRebuildTime = Time.time + 1f / hz;
				RebuildColliderOnly_Internal();
			}
			if (!moveForever && movingOffset >= targetDist)
			{
				break;
			}
			yield return null;
		}
		isMoving = false;
		currentMoveSpeed = 0f;
		RebuildVisualAndCollider();
		if (destroyAfterMove && !endedByBlock)
		{
			yield return new WaitForSeconds(destroyDelay);
			UnityEngine.Object.Destroy(destroyRoot ? destroyRoot.gameObject : base.gameObject);
		}
	}

	private IEnumerator HandleBlockedMove(float blockedOffset)
	{
		endedByBlock = true;
		float visibleBlockedOffset = (movingOffset = Mathf.Max(movingOffset, blockedOffset));
		RebuildVisualAndCollider();
		SetBlockedOutline(true);
		PlayHeadAnim3_OnBlock();
		if (!blockedPenaltyConsumed)
		{
			blockedPenaltyConsumed = true;
			Singleton<GameManager>.Instance?.LoseHeart();
		}
		if (returnCR != null)
		{
			StopCoroutine(returnCR);
		}
		returnCR = StartCoroutine(ReturnRoutine(visibleBlockedOffset, movingOffsetStart));
		yield return null;
		yield return returnCR;
		returnCR = null;
		isMoving = false;
		currentMoveSpeed = 0f;
		currentReturnSpeed = 0f;
		tapCandidate = false;
		SetBlockedOutline(false);
		RebuildVisualAndCollider();
		EnableCollider();
		moveCR = null;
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
			RebuildVisualOnly_Internal();
			if (poly != null && poly.enabled && Time.time >= _nextColliderRebuildTime)
			{
				float hz = Mathf.Max(1f, colliderRebuildHzWhileMoving);
				_nextColliderRebuildTime = Time.time + 1f / hz;
				RebuildColliderOnly_Internal();
			}
			yield return null;
		}
		movingOffset = to;
		currentReturnSpeed = 0f;
		SetBlockedOutline(false);
		RebuildVisualAndCollider();
		EnableCollider();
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

	private void BakeBasePath()
	{
		basePtsLocal = null;
		cum = null;
		cornerS = null;
		totalLen = 0f;
		if (!grid || turnCells == null || turnCells.Count < 2)
		{
			return;
		}
		List<Vector2Int> cells = ExpandCellsByStep(turnCells);
		if (cells.Count < 2)
		{
			return;
		}
		List<Vector3> raw = new List<Vector3>(cells.Count);
		for (int i = 0; i < cells.Count; i++)
		{
			Vector3 pw = grid.CellToWorld(cells[i]);
			pw.z = 0f;
			Vector3 pl = base.transform.InverseTransformPoint(pw);
			pl.z = 0f;
			raw.Add(pl);
		}
		raw = RemoveConsecutiveDuplicates(raw);
		if (raw.Count < 2)
		{
			return;
		}
		float cs = grid.cellSize;
		float r = Mathf.Clamp(cornerRadiusCells, 0f, 0.49f) * cs;
		List<Vector3> smoothed = new List<Vector3>(raw.Count * 3);
		smoothed.Add(raw[0]);
		for (int k = 1; k < raw.Count - 1; k++)
		{
			Vector3 A = raw[k - 1];
			Vector3 B = raw[k];
			Vector3 C = raw[k + 1];
			Vector3 d1 = B - A;
			Vector3 d2 = C - B;
			float len1 = d1.magnitude;
			float len2 = d2.magnitude;
			if (len1 < 1E-06f || len2 < 1E-06f)
			{
				smoothed.Add(B);
				continue;
			}
			d1 /= len1;
			d2 /= len2;
			if (Vector3.Dot(d1, d2) > 0.999f)
			{
				smoothed.Add(B);
				continue;
			}
			float t = Mathf.Min(r, 0.45f * Mathf.Min(len1, len2));
			Vector3 P = B - d1 * t;
			Vector3 Q = B + d2 * t;
			if ((smoothed[smoothed.Count - 1] - P).sqrMagnitude > 1E-10f)
			{
				smoothed.Add(P);
			}
			for (int s = 1; s <= cornerSegments; s++)
			{
				float u = (float)s / (float)cornerSegments;
				Vector3 pt = (1f - u) * (1f - u) * P + 2f * (1f - u) * u * B + u * u * Q;
				smoothed.Add(pt);
			}
		}
		smoothed.Add(raw[raw.Count - 1]);
		smoothed = RemoveConsecutiveDuplicates(smoothed);
		if (smoothed.Count < 2)
		{
			return;
		}
		basePtsLocal = smoothed;
		cum = BuildCum(basePtsLocal);
		totalLen = cum[cum.Count - 1];
		cornerS = new List<float>();
		for (int j = 1; j < raw.Count - 1; j++)
		{
			if (IsTurn(raw[j - 1], raw[j], raw[j + 1]))
			{
				float sCorner = ProjectToArcLength(basePtsLocal, cum, raw[j]);
				cornerS.Add(sCorner);
			}
		}
		movingOffset = 0f;
		CacheHeadAxesFromLastSegment();
	}

	private static bool IsTurn(Vector3 A, Vector3 B, Vector3 C)
	{
		Vector3 d1 = B - A;
		Vector3 d2 = C - B;
		if (d1.sqrMagnitude < 1E-10f || d2.sqrMagnitude < 1E-10f)
		{
			return false;
		}
		d1.Normalize();
		d2.Normalize();
		return Vector3.Dot(d1, d2) < 0.999f;
	}

	public void RebuildVisualAndCollider()
	{
		if (!grid || basePtsLocal == null || basePtsLocal.Count < 2)
		{
			ClearMeshAndCollider();
			return;
		}
		RebuildVisualOnly_Internal();
		RebuildColliderOnly_Internal();
	}

	private void RebuildVisualOnly_Internal()
	{
		if (!grid || basePtsLocal == null || basePtsLocal.Count < 2)
		{
			ClearMeshOnly();
			return;
		}
		float cs = grid.cellSize;
		int sampleCount = Mathf.Max(2, Mathf.CeilToInt(totalLen / cs * (float)samplesPerCell));
		if (maxSampleCount > 0)
		{
			sampleCount = Mathf.Min(sampleCount, maxSampleCount);
		}
		EnsureTempArrays(sampleCount);
		EnsureCenterBuffers(sampleCount);
		float amp = amplitudeCells * cs;
		float waveLen = Mathf.Max(0.0001f, wavelengthCells * cs);
		float maxAmp = 0.35f * cs;
		float phi = (uniformWave ? uniformPhase : phase);
		Vector3 gridOrigin = grid.CellToWorld(new Vector2Int(0, 0));
		gridOrigin.z = 0f;
		for (int k = 0; k < sampleCount; k++)
		{
			float t = ((sampleCount == 1) ? 0f : ((float)k / (float)(sampleCount - 1)));
			float s = t * totalLen;
			float s3 = s + movingOffset;
			Vector3 pl = PointAtExtended(basePtsLocal, cum, s3);
			pl.z = 0f;
			Vector3 pw = base.transform.TransformPoint(pl);
			pw.z = 0f;
			_centerWorldBuf[k] = pw;
		}
		ComputeSmoothFrames(_centerWorldBuf, tangents, normals);
		for (int j = 0; j < sampleCount; j++)
		{
			float t2 = ((sampleCount == 1) ? 0f : ((float)j / (float)(sampleCount - 1)));
			float s2 = t2 * totalLen;
			float s4 = s2 + movingOffset;
			float protectW = CornerProtectWeight_ByCornerS(s4, cs);
			float cw = 0f;
			if (j > 0 && j < sampleCount - 1)
			{
				cw = CornerWeight(tangents[j - 1], tangents[j + 1], cornerSharpness);
			}
			float cornerW = Mathf.Max(protectW, cw);
			float ampUsed = Mathf.Lerp(amp, amp * cornerAmpMul, cornerW);
			float tailW = TailWaveDampWeight(s2, cs);
			float tailAmpMul = TailWaveAmpMul(cs);
			ampUsed = Mathf.Lerp(ampUsed, ampUsed * tailAmpMul, tailW);
			float axT = Mathf.Abs(tangents[j].x);
			float ayT = Mathf.Abs(tangents[j].y);
			float waveCoord = ((ayT >= axT) ? (_centerWorldBuf[j].y - gridOrigin.y) : (_centerWorldBuf[j].x - gridOrigin.x));
			float w = Mathf.Sin(3.14159265f * 2f / waveLen * waveCoord + phi) * ampUsed;
			w = Mathf.Clamp(w, 0f - maxAmp, maxAmp);
			waveArr[j] = w;
		}
		if (waveSmoothIters > 0)
		{
			Smooth1D(waveArr, waveSmoothIters);
		}
		for (int i = 0; i < sampleCount; i++)
		{
			float axT2 = Mathf.Abs(tangents[i].x);
			float ayT2 = Mathf.Abs(tangents[i].y);
			Vector3 nWorld = ((ayT2 >= axT2) ? Vector3.right : Vector3.up);
			Vector3 pW = _centerWorldBuf[i] + nWorld * waveArr[i];
			pW.z = 0f;
			Vector3 pL = base.transform.InverseTransformPoint(pW);
			pL.z = 0f;
			_centerLocalBuf[i] = pL;
		}
		BuildRibbonMesh(_centerLocalBuf, sampleCount, mesh, ref verts, ref uvs, ref tris, ref colors, lineWidth);
		if (blockedOutlineActive)
		{
			RebuildBlockedOutlineOnly_Internal();
		}
		else
		{
			ClearBlockedOutlineOnly();
		}
		UpdateHeadAtEnd_NoWave();
	}

	private void RebuildColliderOnly_Internal()
	{
		if ((bool)poly)
		{
			if (_centerLocalBuf == null || _bufN < 2)
			{
				poly.pathCount = 0;
			}
			else
			{
				BuildPolygonColliderFromRibbon(_centerLocalBuf, _bufN);
			}
		}
	}

	private void EnsureCenterBuffers(int n)
	{
		if (_centerWorldBuf == null || _centerWorldBuf.Length != n)
		{
			_centerWorldBuf = new Vector3[n];
		}
		if (_centerLocalBuf == null || _centerLocalBuf.Length != n)
		{
			_centerLocalBuf = new Vector3[n];
		}
		_bufN = n;
	}

	private void EnsureTempArrays(int n)
	{
		if (waveArr == null || waveArr.Length != n)
		{
			waveArr = new float[n];
		}
		if (tangents == null || tangents.Length != n)
		{
			tangents = new Vector2[n];
		}
		if (normals == null || normals.Length != n)
		{
			normals = new Vector2[n];
		}
	}

	private float CornerProtectWeight_ByCornerS(float s2, float cs)
	{
		if (cornerS == null || cornerS.Count == 0)
		{
			return 0f;
		}
		float protect = Mathf.Max(0f, cornerProtectCells) * cs;
		if (protect <= 1E-06f)
		{
			return 0f;
		}
		float best = float.MaxValue;
		for (int i = 0; i < cornerS.Count; i++)
		{
			float d = Mathf.Abs(s2 - cornerS[i]);
			if (d < best)
			{
				best = d;
			}
		}
		if (best >= protect)
		{
			return 0f;
		}
		float x = 1f - best / protect;
		float j = Mathf.Max(0.05f, cornerProtectCurve);
		return Mathf.Pow(x, j);
	}

	private float TailWaveDampWeight(float s, float cs)
	{
		if (!dampTailWaveWhileMoving || !isMoving)
		{
			return 0f;
		}
		float shortLineW = ShortLineTailBoost01(cs);
		float baseLen = Mathf.Max(0.01f, movingTailWaveLengthCells) * cs;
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

	private float TailWaveAmpMul(float cs)
	{
		float ampMul = Mathf.Clamp01(movingTailWaveAmpMul);
		float shortLineW = ShortLineTailBoost01(cs);
		return Mathf.Lerp(ampMul, Mathf.Min(ampMul, 0.18f), shortLineW);
	}

	private float ShortLineTailBoost01(float cs)
	{
		float shortLenRef = Mathf.Max(0.01f, cs) * 4f;
		if (shortLenRef <= 1E-06f)
		{
			return 0f;
		}
		return 1f - Mathf.Clamp01(totalLen / shortLenRef);
	}

	private void RebuildBlockedOutlineOnly_Internal()
	{
		if (!showBlockedOutline || !blockedOutlineActive || outlineMesh == null || outlineMeshRenderer == null)
		{
			ClearBlockedOutlineOnly();
			return;
		}
		float width = lineWidth + Mathf.Max(0.01f, blockedOutlineExtraWidth);
		if (outlineMaterialInstance != null)
		{
			outlineMaterialInstance.color = blockedOutlineColor;
		}
		BuildRibbonMesh(_centerLocalBuf, _bufN, outlineMesh, ref outlineVerts, ref outlineUvs, ref outlineTris, ref outlineColors, width);
		SyncOutlineSorting();
		outlineMeshRenderer.enabled = true;
	}

	private void BuildRibbonMesh(Vector3[] center, int n, Mesh targetMesh, ref Vector3[] meshVerts, ref Vector2[] meshUvs, ref int[] meshTris, ref Color32[] meshColors, float width)
	{
		if (targetMesh == null)
		{
			return;
		}
		if (n < 2)
		{
			targetMesh.Clear(false);
			return;
		}
		float halfW = Mathf.Max(0.001f, width * 0.5f);
		float capR = halfW * Mathf.Max(0.01f, startCapRadiusMul);
		int capSeg = (roundStartCap ? Mathf.Max(2, startCapSegments) : 0);
		int capVert = (roundStartCap ? (1 + (capSeg + 1)) : 0);
		int vCount = n * 2 + capVert;
		int tCount = (n - 1) * 6 + (roundStartCap ? (capSeg * 3) : 0);
		if (meshVerts == null || meshVerts.Length != vCount)
		{
			meshVerts = new Vector3[vCount];
		}
		if (meshUvs == null || meshUvs.Length != vCount)
		{
			meshUvs = new Vector2[vCount];
		}
		if (meshTris == null || meshTris.Length != tCount)
		{
			meshTris = new int[tCount];
		}
		if (meshColors == null || meshColors.Length != vCount)
		{
			meshColors = new Color32[vCount];
		}
		if (cumLen == null || cumLen.Length != n)
		{
			cumLen = new float[n];
		}
		float total = 0f;
		cumLen[0] = 0f;
		for (int j = 1; j < n; j++)
		{
			total += Vector3.Distance(center[j - 1], center[j]);
			cumLen[j] = total;
		}
		float invTotal = ((total > 1E-06f) ? (1f / total) : 0f);
		float cs = (grid ? grid.cellSize : 1f);
		float fadeLenW = Mathf.Max(0.0001f, fadeStartLengthCells * cs);
		for (int k = 0; k < n; k++)
		{
			Vector3 dir = ((k == 0) ? (center[1] - center[0]) : ((k != n - 1) ? (center[k + 1] - center[k - 1]) : (center[n - 1] - center[n - 2])));
			if (dir.sqrMagnitude < 1E-10f)
			{
				dir = Vector3.right;
			}
			else
			{
				dir.Normalize();
			}
			Vector3 nrm = new Vector3(0f - dir.y, dir.x, 0f);
			int vi = k * 2;
			meshVerts[vi] = center[k] - nrm * halfW;
			meshVerts[vi + 1] = center[k] + nrm * halfW;
			float u = cumLen[k] * invTotal;
			meshUvs[vi] = new Vector2(u, 0f);
			meshUvs[vi + 1] = new Vector2(u, 1f);
			float a3 = 1f;
			if (startFade && fadeStartLengthCells > 0.0001f)
			{
				float x = Mathf.Clamp01(cumLen[k] / fadeLenW);
				x = Mathf.Pow(x, Mathf.Max(0.01f, fadeCurve));
				a3 = Mathf.Lerp(fadeStartAlpha, 1f, x);
			}
			byte aByte = (byte)Mathf.Clamp(Mathf.RoundToInt(a3 * 255f), 0, 255);
			meshColors[vi] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, aByte);
			meshColors[vi + 1] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, aByte);
		}
		int ti = 0;
		for (int i = 0; i < n - 1; i++)
		{
			int a = i * 2;
			int b = a + 1;
			int c = a + 2;
			int d = a + 3;
			meshTris[ti++] = a;
			meshTris[ti++] = c;
			meshTris[ti++] = b;
			meshTris[ti++] = b;
			meshTris[ti++] = c;
			meshTris[ti++] = d;
		}
		if (roundStartCap)
		{
			Vector3 t0 = center[1] - center[0];
			if (t0.sqrMagnitude < 1E-10f)
			{
				t0 = Vector3.right;
			}
			else
			{
				t0.Normalize();
			}
			Vector3 n2 = new Vector3(0f - t0.y, t0.x, 0f);
			int capBase = n * 2;
			meshVerts[capBase] = center[0];
			meshUvs[capBase] = new Vector2(0f, 0.5f);
			byte capA = (byte)Mathf.Clamp(Mathf.RoundToInt((startFade ? fadeStartAlpha : 1f) * 255f), 0, 255);
			meshColors[capBase] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, capA);
			for (int s2 = 0; s2 <= capSeg; s2++)
			{
				float a2 = Mathf.Lerp(3.14159265f / 2f, -3.14159265f / 2f, (float)s2 / (float)capSeg);
				Vector3 p = center[0] + (-t0 * Mathf.Cos(a2) + n2 * Mathf.Sin(a2)) * capR;
				int idx = capBase + 1 + s2;
				meshVerts[idx] = p;
				meshUvs[idx] = new Vector2(0f, 0.5f);
				meshColors[idx] = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, capA);
			}
			for (int s = 0; s < capSeg; s++)
			{
				int cIdx = capBase;
				int p2 = capBase + 1 + s;
				int p3 = capBase + 1 + (s + 1);
				meshTris[ti++] = cIdx;
				meshTris[ti++] = p2;
				meshTris[ti++] = p3;
			}
		}
		targetMesh.Clear(false);
		targetMesh.vertices = meshVerts;
		targetMesh.uv = meshUvs;
		targetMesh.triangles = meshTris;
		targetMesh.colors32 = meshColors;
		targetMesh.RecalculateBounds();
	}

	private void BuildPolygonColliderFromRibbon(Vector3[] center, int n)
	{
		if (!poly)
		{
			return;
		}
		if (n < 2)
		{
			poly.pathCount = 0;
			return;
		}
		float halfW = Mathf.Max(0.001f, lineWidth * 0.5f);
		EnsureTempArrays(n);
		ComputeSmoothFrames(center, tangents, normals);
		bool cap = roundStartCap;
		int capSeg = (cap ? Mathf.Max(2, startCapSegments) : 0);
		float capR = halfW * Mathf.Max(0.01f, startCapRadiusMul);
		int skip0 = (cap ? 1 : 0);
		int leftCount = n - skip0;
		int rightCount = n - skip0;
		int capCount = (cap ? (capSeg + 1) : 0);
		int total = capCount + leftCount + rightCount;
		if (total < 3)
		{
			poly.pathCount = 0;
			return;
		}
		Vector2[] path = new Vector2[total];
		int k = 0;
		if (cap)
		{
			Vector2 t0 = tangents[0];
			if (t0.sqrMagnitude < 1E-08f)
			{
				t0 = center[1] - center[0];
			}
			t0 = SafeNormalize(t0);
			Vector2 n2 = normals[0];
			if (n2.sqrMagnitude < 1E-08f)
			{
				n2 = new Vector2(0f - t0.y, t0.x);
			}
			n2 = SafeNormalize(n2);
			Vector2 c0 = center[0];
			for (int s = 0; s <= capSeg; s++)
			{
				float a = Mathf.Lerp(3.14159265f / 2f, -3.14159265f / 2f, (float)s / (float)capSeg);
				Vector2 p = c0 + (-t0 * Mathf.Cos(a) + n2 * Mathf.Sin(a)) * capR;
				path[k++] = p;
			}
		}
		for (int j = skip0; j < n; j++)
		{
			Vector3 nrm = new Vector3(normals[j].x, normals[j].y, 0f);
			Vector3 left = center[j] - nrm * halfW;
			path[k++] = new Vector2(left.x, left.y);
		}
		for (int i = n - 1; i >= skip0; i--)
		{
			Vector3 nrm2 = new Vector3(normals[i].x, normals[i].y, 0f);
			Vector3 right = center[i] + nrm2 * halfW;
			path[k++] = new Vector2(right.x, right.y);
		}
		if (k != total)
		{
			Array.Resize(ref path, k);
		}
		poly.pathCount = 1;
		poly.SetPath(0, path);
		poly.isTrigger = true;
	}

	private void ClearMeshOnly()
	{
		if ((bool)mesh)
		{
			mesh.Clear(false);
		}
		ClearBlockedOutlineOnly();
	}

	private void ClearMeshAndCollider()
	{
		ClearMeshOnly();
		if ((bool)poly)
		{
			poly.pathCount = 0;
		}
	}

	private bool IsBlockedStep(float fromOffset, float toOffset)
	{
		if (basePtsLocal == null || basePtsLocal.Count < 2)
		{
			return false;
		}
		float cs = grid.cellSize;
		Vector3 p0L = PointAtExtended(basePtsLocal, cum, totalLen + fromOffset);
		Vector3 p1L = PointAtExtended(basePtsLocal, cum, totalLen + toOffset);
		Vector3 p0 = base.transform.TransformPoint(p0L);
		Vector3 p1 = base.transform.TransformPoint(p1L);
		p0.z = 0f;
		p1.z = 0f;
		Vector2 dir = p1 - p0;
		float dist = dir.magnitude;
		if (dist < 1E-06f)
		{
			return false;
		}
		dir /= dist;
		float probeDist = Mathf.Max(0.01f, probeAheadCells) * cs;
		float radius = Mathf.Max(0.01f, lineWidth * probeRadiusMul);
		ContactFilter2D filter = default(ContactFilter2D);
		filter.useLayerMask = true;
		filter.layerMask = lineLayerMask;
		if (filter.layerMask.value == 0)
		{
			filter.layerMask = -1;
		}
		filter.useTriggers = true;
		float castDist = Mathf.Max(probeDist, dist + probeDist);
		int hitCount = Physics2D.CircleCast(p0, radius, dir, filter, _hitsBuf, castDist);
		for (int i = 0; i < hitCount; i++)
		{
			RaycastHit2D h = _hitsBuf[i];
			if ((bool)h.collider && !(h.collider == poly) && !h.collider.transform.IsChildOf(base.transform))
			{
				return true;
			}
		}
		return IsBlockedByOtherLineGeometry(p0, dir, castDist, radius);
	}

	private bool IsBlockedByOtherLineGeometry(Vector2 sweepStart, Vector2 dir, float castDist, float radius)
	{
		GridWavyLineMesh[] lines = UnityEngine.Object.FindObjectsOfType<GridWavyLineMesh>();
		if (lines == null || lines.Length == 0)
		{
			return false;
		}
		Vector2 sweepEnd = sweepStart + dir * castDist;
		foreach (GridWavyLineMesh other in lines)
		{
			if (other == null || other == this || !other.isActiveAndEnabled || other.transform.IsChildOf(base.transform))
			{
				continue;
			}
			float combinedRadius = radius + Mathf.Max(0.01f, other.lineWidth * 0.5f);
			float combinedRadiusSq = combinedRadius * combinedRadius;
			if (other._centerWorldBuf != null && other._bufN >= 2)
			{
				for (int p2 = 1; p2 < other._bufN; p2++)
				{
					Vector2 a = other._centerWorldBuf[p2 - 1];
					Vector2 b = other._centerWorldBuf[p2];
					if (SegmentDistanceSq(sweepStart, sweepEnd, a, b) <= combinedRadiusSq)
					{
						return true;
					}
				}
			}
			else
			{
				if (other.basePtsLocal == null || other.cum == null || other.basePtsLocal.Count < 2)
				{
					continue;
				}
				float otherCellSize = ((other.grid != null) ? other.grid.cellSize : Mathf.Max(0.01f, grid.cellSize));
				int sampleCount = Mathf.Max(2, Mathf.CeilToInt(other.totalLen / Mathf.Max(0.01f, otherCellSize) * (float)other.samplesPerCell));
				if (other.maxSampleCount > 0)
				{
					sampleCount = Mathf.Min(sampleCount, other.maxSampleCount);
				}
				Vector2 prev = other.GetCenterWorldAtNormalized(0f);
				for (int p = 1; p < sampleCount; p++)
				{
					float t = (float)p / (float)(sampleCount - 1);
					Vector2 cur = other.GetCenterWorldAtNormalized(t);
					if (SegmentDistanceSq(sweepStart, sweepEnd, prev, cur) <= combinedRadiusSq)
					{
						return true;
					}
					prev = cur;
				}
			}
		}
		return false;
	}

	private Vector2 GetCenterWorldAtNormalized(float t)
	{
		float s = Mathf.Clamp01(t) * totalLen + movingOffset;
		Vector3 p = PointAtExtended(basePtsLocal, cum, s);
		p = base.transform.TransformPoint(p);
		return new Vector2(p.x, p.y);
	}

	private static float SegmentDistanceSq(Vector2 a0, Vector2 a1, Vector2 b0, Vector2 b1)
	{
		if (SegmentsIntersect(a0, a1, b0, b1))
		{
			return 0f;
		}
		float d0 = PointSegmentDistanceSq(a0, b0, b1);
		float d1 = PointSegmentDistanceSq(a1, b0, b1);
		float d2 = PointSegmentDistanceSq(b0, a0, a1);
		float d3 = PointSegmentDistanceSq(b1, a0, a1);
		return Mathf.Min(Mathf.Min(d0, d1), Mathf.Min(d2, d3));
	}

	private static bool SegmentsIntersect(Vector2 a0, Vector2 a1, Vector2 b0, Vector2 b1)
	{
		float d1 = Cross(a1 - a0, b0 - a0);
		float d2 = Cross(a1 - a0, b1 - a0);
		float d3 = Cross(b1 - b0, a0 - b0);
		float d4 = Cross(b1 - b0, a1 - b0);
		if (Mathf.Abs(d1) <= 1E-06f && IsPointOnSegment(b0, a0, a1))
		{
			return true;
		}
		if (Mathf.Abs(d2) <= 1E-06f && IsPointOnSegment(b1, a0, a1))
		{
			return true;
		}
		if (Mathf.Abs(d3) <= 1E-06f && IsPointOnSegment(a0, b0, b1))
		{
			return true;
		}
		if (Mathf.Abs(d4) <= 1E-06f && IsPointOnSegment(a1, b0, b1))
		{
			return true;
		}
		return ((d1 > 1E-06f && d2 < -1E-06f) || (d1 < -1E-06f && d2 > 1E-06f)) && ((d3 > 1E-06f && d4 < -1E-06f) || (d3 < -1E-06f && d4 > 1E-06f));
	}

	private static bool IsPointOnSegment(Vector2 p, Vector2 a, Vector2 b)
	{
		return p.x >= Mathf.Min(a.x, b.x) - 1E-05f && p.x <= Mathf.Max(a.x, b.x) + 1E-05f && p.y >= Mathf.Min(a.y, b.y) - 1E-05f && p.y <= Mathf.Max(a.y, b.y) + 1E-05f;
	}

	private static float PointSegmentDistanceSq(Vector2 p, Vector2 a, Vector2 b)
	{
		Vector2 ab = b - a;
		float lenSq = Vector2.Dot(ab, ab);
		if (lenSq <= 1E-08f)
		{
			return (p - a).sqrMagnitude;
		}
		float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
		Vector2 closest = a + ab * t;
		return (p - closest).sqrMagnitude;
	}

	private static float Cross(Vector2 a, Vector2 b)
	{
		return a.x * b.y - a.y * b.x;
	}

	private static Vector2 SafeNormalize(Vector2 v)
	{
		float i = v.magnitude;
		return (i < 1E-06f) ? Vector2.right : (v / i);
	}

	private static void ComputeSmoothFrames(Vector3[] center, Vector2[] tangents, Vector2[] normals)
	{
		int j = center.Length;
		if (j < 2)
		{
			return;
		}
		Vector2 prevN = Vector2.up;
		for (int i = 0; i < j; i++)
		{
			Vector2 t = ((i == 0) ? ((Vector2)(center[1] - center[0])) : ((i != j - 1) ? ((Vector2)(center[i + 1] - center[i - 1])) : ((Vector2)(center[j - 1] - center[j - 2]))));
			t = SafeNormalize(t);
			Vector2 nPerp = new Vector2(0f - t.y, t.x);
			if (Vector2.Dot(nPerp, prevN) < 0f)
			{
				nPerp = -nPerp;
			}
			tangents[i] = t;
			normals[i] = nPerp;
			prevN = nPerp;
		}
	}

	private static float CornerWeight(Vector2 tPrev, Vector2 tNext, float sharpness = 2f)
	{
		float d = Mathf.Clamp(Vector2.Dot(tPrev, tNext), -1f, 1f);
		float w = 1f - Mathf.InverseLerp(1f, 0f, d);
		return Mathf.Pow(w, Mathf.Max(0.01f, sharpness));
	}

	private static void Smooth1D(float[] a, int iters = 2)
	{
		int l = a.Length;
		if (l < 3)
		{
			return;
		}
		float[] tmp = new float[l];
		for (int k = 0; k < iters; k++)
		{
			tmp[0] = a[0];
			tmp[l - 1] = a[l - 1];
			for (int j = 1; j < l - 1; j++)
			{
				tmp[j] = (a[j - 1] + a[j] * 2f + a[j + 1]) * 0.25f;
			}
			for (int i = 0; i < l; i++)
			{
				a[i] = tmp[i];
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

	private static List<float> BuildCum(List<Vector3> pts)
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

	private static Vector3 PointAtExtended(List<Vector3> pts, List<float> c, float dist)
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
				dir = Vector3.right;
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

	private static float ProjectToArcLength(List<Vector3> pts, List<float> cum, Vector3 worldPoint)
	{
		float bestS = 0f;
		float bestD2 = float.MaxValue;
		for (int i = 0; i < pts.Count - 1; i++)
		{
			Vector3 a = pts[i];
			Vector3 b = pts[i + 1];
			Vector3 ab = b - a;
			float ab2 = ab.sqrMagnitude;
			if (!(ab2 < 1E-10f))
			{
				float t = Vector3.Dot(worldPoint - a, ab) / ab2;
				t = Mathf.Clamp01(t);
				Vector3 proj = a + ab * t;
				float d2 = (worldPoint - proj).sqrMagnitude;
				if (d2 < bestD2)
				{
					bestD2 = d2;
					bestS = Mathf.Lerp(cum[i], cum[i + 1], t);
				}
			}
		}
		return bestS;
	}

	private void CacheHeadAxesFromLastSegment()
	{
		headAxisReady = false;
		if (turnCells == null || turnCells.Count < 2 || grid == null)
		{
			return;
		}
		Vector2Int a = turnCells[turnCells.Count - 2];
		Vector2Int b = turnCells[turnCells.Count - 1];
		Vector2Int d = b - a;
		if (d == Vector2Int.zero)
		{
			headForwardAxisW = Vector3.right;
			headSideAxisW = Vector3.up;
			headAxisReady = true;
			return;
		}
		if (Mathf.Abs(d.x) >= Mathf.Abs(d.y))
		{
			headForwardAxisW = ((d.x >= 0) ? Vector3.right : Vector3.left);
		}
		else
		{
			headForwardAxisW = ((d.y >= 0) ? Vector3.up : Vector3.down);
		}
		bool forwardIsVertical = Mathf.Abs(headForwardAxisW.y) > 0.5f;
		headSideAxisW = (forwardIsVertical ? Vector3.right : Vector3.up);
		headAxisReady = true;
	}

	private void EnableCollider()
	{
		if ((bool)poly)
		{
			poly.enabled = true;
			if (_handleAnimCR != null)
			{
				StopCoroutine(_handleAnimCR);
			}
			_handleAnimCR = StartCoroutine(HandleAnim(2f));
		}
	}

	private void DisableCollider()
	{
		if ((bool)poly)
		{
			poly.enabled = false;
		}
	}

	private IEnumerator HandleAnim(float time)
	{
		yield return new WaitForSeconds(time);
		SetBaseAnimSafe("idle1", true);
	}

	private void EraseSelf()
	{
		if (!isMoving)
		{
			if (registeredToGM && Singleton<GameManager>.Instance != null)
			{
				Singleton<GameManager>.Instance.UnregisterLine();
				registeredToGM = false;
			}
			UnityEngine.Object.Destroy(destroyRoot ? destroyRoot.gameObject : base.gameObject);
		}
	}

	public bool TryGetPreviewPathWorld(out Vector3[] worldPoints)
	{
		worldPoints = null;
		if (basePtsLocal == null || basePtsLocal.Count < 2 || cum == null || cum.Count < 2 || grid == null)
		{
			return false;
		}
		Vector3 endLocal = PointAtExtended(basePtsLocal, cum, totalLen + movingOffset);
		Vector3 endWorld = base.transform.TransformPoint(endLocal);
		endWorld.z = 0f;
		Vector3 aL = basePtsLocal[basePtsLocal.Count - 2];
		Vector3 bL = basePtsLocal[basePtsLocal.Count - 1];
		Vector3 aW = base.transform.TransformPoint(aL);
		Vector3 bW = base.transform.TransformPoint(bL);
		Vector3 dir = bW - aW;
		dir.z = 0f;
		if (dir.sqrMagnitude < 1E-08f)
		{
			dir = headForwardAxisW;
		}
		dir.Normalize();
		float length = GetDestroyOutsideBoardDistance();
		worldPoints = new Vector3[2];
		worldPoints[0] = endWorld;
		worldPoints[1] = endWorld + dir * length;
		return true;
	}

	public bool CanExitWithoutBlock_ForHint()
	{
		if (isMoving)
		{
			return false;
		}
		if (basePtsLocal == null || basePtsLocal.Count < 2)
		{
			return false;
		}
		if (!grid)
		{
			return false;
		}
		Vector3 endLocal = PointAtExtended(basePtsLocal, cum, totalLen + movingOffset);
		Vector3 endWorld = base.transform.TransformPoint(endLocal);
		endWorld.z = 0f;
		Vector3 aL = basePtsLocal[basePtsLocal.Count - 2];
		Vector3 bL = basePtsLocal[basePtsLocal.Count - 1];
		Vector3 aW = base.transform.TransformPoint(aL);
		Vector3 bW = base.transform.TransformPoint(bL);
		Vector2 dir = bW - aW;
		float mag = dir.magnitude;
		if (mag < 1E-06f)
		{
			return true;
		}
		dir /= mag;
		float cs = grid.cellSize;
		float castDist = GetDestroyOutsideBoardDistance();
		float radius = Mathf.Max(0.01f, lineWidth * probeRadiusMul);
		ContactFilter2D filter = default(ContactFilter2D);
		filter.useLayerMask = true;
		filter.layerMask = lineLayerMask;
		if (filter.layerMask.value == 0)
		{
			filter.layerMask = -1;
		}
		filter.useTriggers = true;
		int hitCount = Physics2D.CircleCast(endWorld, radius, dir, filter, _hitsBuf, castDist);
		for (int i = 0; i < hitCount; i++)
		{
			RaycastHit2D h = _hitsBuf[i];
			if ((bool)h.collider && !(h.collider == poly) && !h.collider.transform.IsChildOf(base.transform))
			{
				return false;
			}
		}
		return true;
	}

	public void SetHintHighlight(bool on)
	{
		if (!meshRenderer)
		{
			return;
		}
		if (_headRenderer == null && head != null)
		{
			_headRenderer = head.GetComponent<Renderer>();
		}
		if (on && !_hinted)
		{
			_hintSortBackup = meshRenderer.sortingOrder;
			meshRenderer.sortingOrder = _hintSortBackup + 100;
			if (_headRenderer != null)
			{
				_hintHeadSortBackup = _headRenderer.sortingOrder;
				_headRenderer.sortingOrder = meshRenderer.sortingOrder + 1;
			}
			SetBaseAnimSafe("idle2", true);
			_hinted = true;
		}
		else if (!on && _hinted)
		{
			meshRenderer.sortingOrder = _hintSortBackup;
			if (_headRenderer != null)
			{
				_headRenderer.sortingOrder = _hintHeadSortBackup;
			}
			SetBaseAnimSafe("idle1", true);
			_hinted = false;
		}
		SyncOutlineSorting();
	}

	public Vector3 GetHintFocusWorldPosition()
	{
		if (meshRenderer != null)
		{
			Vector3 center = meshRenderer.bounds.center;
			center.z = 0f;
			return center;
		}
		if (poly != null)
		{
			Vector3 center2 = poly.bounds.center;
			center2.z = 0f;
			return center2;
		}
		Vector3 fallback = base.transform.position;
		fallback.z = 0f;
		return fallback;
	}

	private void PlayHeadAnim3_OnBlock()
	{
		if (!(head == null) && head.AnimationState != null)
		{
			float dur = (head.Skeleton?.Data?.FindAnimation("idle3"))?.Duration ?? 0.5f;
			_animLock = true;
			_animLockUntil = Time.time + dur;
			if (_handleAnimCR != null)
			{
				StopCoroutine(_handleAnimCR);
			}
			_handleAnimCR = null;
			head.AnimationState.SetAnimation(0, "idle3", false);
			head.AnimationState.AddAnimation(0, "idle1", true, 0f);
			StartCoroutine(ReleaseAnimLockAfter(dur + 0.05f));
		}
	}

	private IEnumerator ReleaseAnimLockAfter(float t)
	{
		yield return new WaitForSeconds(t);
		_animLock = false;
	}

	private void SetBaseAnimSafe(string animName, bool loop)
	{
		if (!(head == null) && head.AnimationState != null && (!_animLock || !(Time.time < _animLockUntil)))
		{
			head.AnimationState.SetAnimation(0, animName, loop);
		}
	}

	private void OnBlockedNowOrDuringMove()
	{
		SetBlockedOutline(true);
		PlayHeadAnim3_OnBlock();
		EnableCollider();
		if (!blockedPenaltyConsumed)
		{
			blockedPenaltyConsumed = true;
			Singleton<GameManager>.Instance?.LoseHeart();
		}
	}

	private float GetDestroyOutsideBoardDistance()
	{
		if (!grid)
		{
			return 6f;
		}
		return Mathf.Max(0.1f, 6f) * grid.cellSize;
	}

	private void EnsureOutlineVisualObjects()
	{
		if (outlineMeshFilter == null || outlineMeshRenderer == null)
		{
			Transform child = base.transform.Find("BlockedOutline");
			GameObject go;
			if (child != null)
			{
				go = child.gameObject;
			}
			else
			{
				go = new GameObject("BlockedOutline");
				go.transform.SetParent(base.transform, false);
				go.transform.localPosition = Vector3.zero;
				go.transform.localRotation = Quaternion.identity;
				go.transform.localScale = Vector3.one;
			}
			outlineMeshFilter = go.GetComponent<MeshFilter>();
			if (!outlineMeshFilter)
			{
				outlineMeshFilter = go.AddComponent<MeshFilter>();
			}
			outlineMeshRenderer = go.GetComponent<MeshRenderer>();
			if (!outlineMeshRenderer)
			{
				outlineMeshRenderer = go.AddComponent<MeshRenderer>();
			}
		}
		if (outlineMesh == null)
		{
			outlineMesh = new Mesh();
			outlineMesh.name = "GridWavyLineBlockedOutline";
			outlineMesh.MarkDynamic();
		}
		outlineMeshFilter.sharedMesh = outlineMesh;
		Material baseMaterial = ((material != null) ? material : ((meshRenderer != null) ? meshRenderer.sharedMaterial : null));
		if (outlineMaterialInstance == null)
		{
			if (baseMaterial != null)
			{
				outlineMaterialInstance = new Material(baseMaterial);
			}
			else
			{
				outlineMaterialInstance = new Material(Shader.Find("Sprites/Default"));
			}
		}
		outlineMaterialInstance.color = blockedOutlineColor;
		outlineMeshRenderer.sharedMaterial = outlineMaterialInstance;
		SyncOutlineSorting();
		outlineMeshRenderer.enabled = false;
	}

	private void SyncOutlineSorting()
	{
		if (!(outlineMeshRenderer == null) && !(meshRenderer == null))
		{
			outlineMeshRenderer.sortingLayerID = meshRenderer.sortingLayerID;
			outlineMeshRenderer.sortingOrder = meshRenderer.sortingOrder - 1;
		}
	}

	private void SetBlockedOutline(bool on)
	{
		blockedOutlineActive = showBlockedOutline && on;
		if (outlineMeshRenderer == null || outlineMesh == null)
		{
			return;
		}
		if (!blockedOutlineActive)
		{
			ClearBlockedOutlineOnly();
			return;
		}
		SyncOutlineSorting();
		if (_centerLocalBuf != null && _bufN >= 2)
		{
			RebuildBlockedOutlineOnly_Internal();
		}
	}

	private void ClearBlockedOutlineOnly()
	{
		if (outlineMesh != null)
		{
			outlineMesh.Clear(false);
		}
		if (outlineMeshRenderer != null)
		{
			outlineMeshRenderer.enabled = false;
		}
	}
}
