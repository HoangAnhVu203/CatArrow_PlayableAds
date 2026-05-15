using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Spine.Unity;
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
    [SerializeField] public float headForwardOffsetCells = 0.0f;
    [SerializeField] public float headSideOffsetCells = 0.0f;
    public bool rotateHeadAlongDirection = true;
    [SerializeField] public float headYOffsetWorld = -0.2f;
    public float headDownAlongLineCells = 0.25f;

    [Header("Caps")]
    public bool roundStartCap = true;
    [Range(2, 24)] public int startCapSegments = 10;
    [Range(0.2f, 2f)] public float startCapRadiusMul = 1f;

    [Header("Base path in GRID (turn points)")]
    public List<Vector2Int> turnCells = new List<Vector2Int>();

    [Header("Visual")]
    [Range(0.02f, 1f)] public float lineWidth = 0.18f;
    public Material material;

    [Header("Blocked Outline")]
    public bool showBlockedOutline = true;
    [Range(0.01f, 0.4f)] private float blockedOutlineExtraWidth = 0.04f;
    private Color blockedOutlineColor = new Color(0.5647059f, 0.38039216f, 0.21568628f, 1.0f);

    [Header("Start Fade (vertex alpha)")]
    public bool startFade = true;
    [Range(0f, 5f)] public float fadeStartLengthCells = 1.2f;
    [Range(0f, 1f)] public float fadeStartAlpha = 0.15f;
    [Range(0.2f, 4f)] public float fadeCurve = 1.6f;

    [Header("Wave Params (CELL units)")]
    [Range(0f, 0.45f)] public float amplitudeCells = 0.22f;
    [Range(0.5f, 6f)] public float wavelengthCells = 2.2f;
    public float phase = 0f;

    [Header("Uniform Wave (global)")]
    public bool uniformWave = true;
    public float uniformPhase = 0f;

    [Header("Sampling")]
    [Range(6, 80)] public int samplesPerCell = 18;

    [Header("Smoothing Corners (base path)")]
    [Range(0f, 0.49f)] public float cornerRadiusCells = 0.35f;
    [Range(2, 16)] public int cornerSegments = 10;

    [Header("Corner Protection (anti-broken corners)")]
    [Range(0f, 2.5f)] public float cornerProtectCells = 1.05f;
    [Range(0.05f, 1f)] public float cornerProtectCurve = 0.35f;

    [Header("Wave Quality")]
    [Range(0, 6)] public int waveSmoothIters = 2;
    [Range(0f, 1f)] public float cornerAmpMul = 0.25f;
    [Range(0.5f, 6f)] public float cornerSharpness = 2.0f;

    [Header("Tail Wave Damp While Moving")]
    public bool dampTailWaveWhileMoving = true;
    [Range(0f, 1f)] public float movingTailWaveAmpMul = 0.45f;
    [Range(0.1f, 4f)] public float movingTailWaveLengthCells = 1.15f;

    [Header("Click Move")]
    public bool moveOnClick = true;
    [Range(0.1f, 20f)] public float moveSpeedCellsPerSec = 6f;
    [Range(0.5f, 3f)] public float moveSpeedMultiplier = 2.0f;

    [Header("Tap Gesture")]
    [SerializeField] private float tapMaxDuration = 0.2f;
    [SerializeField] private float tapMaxMovePx = 12f;

    [Header("Move Smoothing")]
    public bool smoothMovement = true;
    [Range(1f, 80f)] public float moveAccelerationCellsPerSec2 = 28f;
    [Range(1f, 80f)] public float moveDecelerationCellsPerSec2 = 36f;
    [Range(0.05f, 1f)] public float minMoveSpeedRatio = 0.2f;
    [Range(0.1f, 4f)] public float smoothMoveDistanceCells = 0.9f;
    [Range(1f, 80f)] public float returnAccelerationCellsPerSec2 = 42f;
    [Range(1f, 80f)] public float returnDecelerationCellsPerSec2 = 48f;

    [Header("Move Mode")]
    public bool moveForever = true;
    [Range(0f, 50f)] public float extraOutCells = 6f;

    [Header("Destroy")]
    public bool destroyAfterMove = false;
    [Range(0.1f, 10f)] public float destroyDelay = 2f;

    [Header("Block Check (prevent move if blocked ahead)")]
    public bool blockIfAhead = true;
    public LayerMask lineLayerMask = ~0;
    [Range(0.05f, 2f)] public float probeAheadCells = 0.35f;
    [Range(0.2f, 1.5f)] public float probeRadiusMul = 0.75f;

    [Header("On Collision")]
    public bool returnToStartOnBlock = true;
    [Range(2f, 30f)] public float returnSpeedCellsPerSec = 12f;
    [Range(0.01f, 0.5f)] public float returnStopEpsCells = 0.02f;

    [Header("Head Rotation Fix")]
    public float headAngleOffset = 0f;

    public bool flipHeadWhenLeft = true;
    public bool spineFacesLeftByDefault = false;

    // ===================== OPTIMIZE (NO FUNCTION CHANGE) =====================
    [Header("Performance (no gameplay change)")]
    [Tooltip("Giới hạn số sample tối đa để tránh line quá dài -> quá nặng.")]
    [Range(64, 1000)] public int maxSampleCount = 360;

    [Tooltip("Trong lúc line đang move, chỉ rebuild collider theo tần suất này (Hz). Visual vẫn update mỗi frame.")]
    [Range(1f, 60f)] public float colliderRebuildHzWhileMoving = 12f;

    [Tooltip("Trong lúc move, chỉ kiểm tra block theo tần suất này (Hz) thay vì mỗi frame.")]
    [Range(1f, 60f)] public float blockCheckHzWhileMoving = 20f;

    // ===================== runtime =====================

    Camera cam;
    Mesh mesh;
    Vector3[] verts;
    Vector2[] uvs;
    int[] tris;
    Color32[] colors;
    Mesh outlineMesh;
    MeshFilter outlineMeshFilter;
    MeshRenderer outlineMeshRenderer;
    Material outlineMaterialInstance;
    Vector3[] outlineVerts;
    Vector2[] outlineUvs;
    int[] outlineTris;
    Color32[] outlineColors;
    bool blockedOutlineActive;
    int _hintSortBackup;
    bool _hinted;
    int _hintHeadSortBackup;
    Renderer _headRenderer;
    // ===== Anim lock (prevent overriding) =====
    bool _animLock;
    float _animLockUntil;
    Coroutine _handleAnimCR;
    private bool blockedPenaltyConsumed = false;

    // path (centerline in local)
    List<Vector3> basePtsLocal;
    List<float> cum;
    float totalLen;

    // corner positions in arc-length (for protection)
    List<float> cornerS;

    float movingOffset;
    float movingOffsetStart;
    float currentMoveSpeed;
    float currentReturnSpeed;
    bool isMoving;
    bool endedByBlock;
    bool tapCandidate;
    Vector2 tapStartScreenPos;
    float tapStartTime;

    Coroutine moveCR;
    Coroutine returnCR;

    // temp arrays to avoid GC
    float[] cumLen;
    float[] waveArr;
    Vector2[] tangents;
    Vector2[] normals;

    // buffers to avoid allocations in rebuild
    Vector3[] _centerWorldBuf;
    Vector3[] _centerLocalBuf;
    int _bufN;

    // physics hits buffer (avoid new RaycastHit2D[])
    static RaycastHit2D[] _hitsBuf = new RaycastHit2D[32];

    // throttles
    float _nextColliderRebuildTime = 0f;
    float _nextBlockCheckTime = 0f;

    // Cached axis for head so offset never flips
    Vector3 headForwardAxisW = Vector3.right; // world
    Vector3 headSideAxisW = Vector3.up;       // world
    bool headAxisReady = false;
    bool registeredToGM = false;
    static readonly List<RaycastResult> _uiHits = new List<RaycastResult>(32);
    const float DestroyOutsideBoardCells = 6f;
    public bool IsMoving => isMoving;
    public Color VisualColor => GetVisualColor();

    void Awake()
    {
        if (!grid) grid = FindObjectOfType<GridManager>();
        if (!meshFilter) meshFilter = GetComponent<MeshFilter>();
        if (!meshRenderer) meshRenderer = GetComponent<MeshRenderer>();
        if (!destroyRoot) destroyRoot = transform;

        poly = GetComponent<PolygonCollider2D>();
        if (!poly) poly = gameObject.AddComponent<PolygonCollider2D>();
        poly.isTrigger = true;

        cam = Camera.main;

        if (!mesh)
        {
            mesh = new Mesh();
            mesh.name = "GridWavyLineMesh";
            mesh.MarkDynamic();
            meshFilter.sharedMesh = mesh;
        }

        if (material) meshRenderer.sharedMaterial = material;

        EnsureOutlineVisualObjects();
        SetBlockedOutline(false);
    }

    void OnEnable()
    {
        if (!registeredToGM && GameManager.Instance != null)
        {
            GameManager.Instance.RegisterLine();
            registeredToGM = true;
        }

    }

    void Start()
    {
        if (!grid) return;
        BakeBasePath();
        BuildHead();
        RebuildVisualAndCollider();
    }

    void Update()
    {
        if (!moveOnClick) return;
        if (isMoving) return;
        if (!grid || !cam) return;

        if (IsPointerBlockedByUI()) return;

        if (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0) || Input.GetMouseButtonUp(0))
        {
            HandleTapGesture(
                Input.GetMouseButtonDown(0),
                Input.GetMouseButton(0),
                Input.GetMouseButtonUp(0),
                Input.mousePosition
            );
        }

        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);
            HandleTapGesture(
                touch.phase == TouchPhase.Began,
                touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary,
                touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled,
                touch.position
            );
        }
    }

    void HandleTapGesture(bool wasPressedThisFrame, bool isPressed, bool wasReleasedThisFrame, Vector2 screenPos)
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
                tapCandidate = false;
            else if ((screenPos - tapStartScreenPos).sqrMagnitude > tapMaxMovePx * tapMaxMovePx)
                tapCandidate = false;
        }

        if (!wasReleasedThisFrame) return;

        bool shouldPick =
            tapCandidate &&
            Time.unscaledTime - tapStartTime <= tapMaxDuration &&
            (screenPos - tapStartScreenPos).sqrMagnitude <= tapMaxMovePx * tapMaxMovePx;

        tapCandidate = false;

        if (shouldPick)
            TryPick(screenPos);
    }

    bool IsPointerBlockedByUI()
    {
        if (EventSystem.current == null) return false;

        if (Input.mousePresent)
        {
            Vector2 pos = Input.mousePosition;
            return IsUIHit(pos);
        }

        if (Input.touchCount > 0)
        {
            Vector2 pos = Input.GetTouch(0).position;
            return IsUIHit(pos);
        }

        return false;
    }

    bool IsUIHit(Vector2 screenPos)
    {
        var ped = new PointerEventData(EventSystem.current);
        ped.position = screenPos;

        _uiHits.Clear();
        EventSystem.current.RaycastAll(ped, _uiHits);

        return _uiHits.Count > 0;
    }

    void OnDisable()
    {
        if (registeredToGM && GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterLine();
            registeredToGM = false;
        }
    }

    void OnDestroy()
    {
        if (outlineMaterialInstance != null)
            Destroy(outlineMaterialInstance);

        if (outlineMesh != null)
            Destroy(outlineMesh);
    }

    void BuildHead()
    {
        if (!headPrefab) return;

        if (head) Destroy(head.gameObject);
        head = Instantiate(headPrefab, transform);
        _headRenderer = head != null ? head.GetComponent<Renderer>() : null;
    }

    void UpdateHeadAtEnd_NoWave()
    {
        if (!head) return;
        if (!grid || basePtsLocal == null || basePtsLocal.Count < 2) return;
        if (!headAxisReady) CacheHeadAxesFromLastSegment();

        float cs = grid.cellSize;

        float sEnd = totalLen + movingOffset;
        Vector3 pL = PointAtExtended(basePtsLocal, cum, sEnd);
        Vector3 p = transform.TransformPoint(pL);
        p.z = 0f;

        p += headForwardAxisW * (headForwardOffsetCells * cs);
        p += headSideAxisW * (headSideOffsetCells * cs);
        p += headSideAxisW * (headDownAlongLineCells * cs);

        p.y += headYOffsetWorld;
        p.z = 0f;

        Transform ht = head.transform;
        ht.position = p;

        if (rotateHeadAlongDirection)
        {
            Vector3 f = headForwardAxisW.normalized;
            bool goingLeft = (f.x < -0.001f);

            if (flipHeadWhenLeft && Mathf.Abs(f.x) > Mathf.Abs(f.y))
            {
                float angle = Mathf.Atan2(f.y, f.x) * Mathf.Rad2Deg;

                angle = 0f;

                ht.rotation = Quaternion.Euler(0f, 0f, angle + headAngleOffset);

                float sx = Mathf.Abs(head.Skeleton.ScaleX);
                bool needFlip = goingLeft;

                if (spineFacesLeftByDefault) needFlip = !needFlip;

                head.Skeleton.ScaleX = needFlip ? -sx : sx;
            }
            else
            {
                float angle = Mathf.Atan2(f.y, f.x) * Mathf.Rad2Deg;

                if (spineFacesLeftByDefault) angle += 180f;

                ht.rotation = Quaternion.Euler(0f, 0f, angle + headAngleOffset);

                float sx = Mathf.Abs(head.Skeleton.ScaleX);
                head.Skeleton.ScaleX = sx;
            }
        }
    }

    void TryPick(Vector2 screenPos)
    {
        if (IsPointerBlockedByUI()) return;
        if (GameManager.Instance != null && GameManager.Instance.CurrentState != GameManager.GameState.GamePlay)
            return;

        if (!IsPointerOverSelf(screenPos))
            return;

        if (GameManager.Instance != null && GameManager.Instance.EraseMode)
        {
            AudioManager.Instance.PlaySoundClickLine();
            GameManager.Instance.NotifyEraseConsumed();
            GameManager.Instance.SetEraseMode(false);
            EraseSelf();
            return;
        }

        if (GameManager.Instance != null && GameManager.Instance.ShowPathMode)
        {
            GameManager.Instance.SetShowPathMode(false);
        }

        if (GameManager.Instance != null && GameManager.Instance.HintMode)
        {
            if (!_hinted)
                return;

            GameManager.Instance.NotifyHintTargetConsumed(this);
            GameManager.Instance.SetHintMode(false);
        }

        AudioManager.Instance.PlaySoundClickLine();

        SetBlockedOutline(false);

        SetBaseAnimSafe("idle2", true);

        if (basePtsLocal == null || basePtsLocal.Count < 2)
        {
            OnBlockedNowOrDuringMove();
            return;
        }



        StartMove();
    }

    bool IsPointerOverSelf(Vector2 screenPos)
    {
        if (!grid || !cam || !poly)
            return false;

        Ray ray = cam.ScreenPointToRay(screenPos);
        RaycastHit2D hit = Physics2D.GetRayIntersection(ray, Mathf.Infinity);
        return hit.collider == poly;
    }

    public void StartMove()
    {
        if (isMoving) return;
        if (basePtsLocal == null || basePtsLocal.Count < 2) return;

        movingOffsetStart = movingOffset;
        SetBlockedOutline(false);
        DisableCollider();
        if (GameManager.Instance != null)
            GameManager.Instance.NotifyLineStartMove(this);

        if (moveCR != null) StopCoroutine(moveCR);
        if (returnCR != null) StopCoroutine(returnCR);

        // reset throttles so first frame will update
        _nextColliderRebuildTime = 0f;
        _nextBlockCheckTime = 0f;
        currentMoveSpeed = 0f;

        moveCR = StartCoroutine(MoveRoutine());
    }

    Color GetVisualColor()
    {
        Material mat = null;

        if (meshRenderer != null)
            mat = meshRenderer.sharedMaterial;

        if (mat == null)
            mat = material;

        if (mat != null)
        {
            if (mat.HasProperty("_BaseColor"))
                return mat.GetColor("_BaseColor");

            if (mat.HasProperty("_Color"))
                return mat.GetColor("_Color");

            return mat.color;
        }

        return Color.white;
    }

    IEnumerator MoveRoutine()
    {
        isMoving = true;

        if (!destroyAfterMove)
            EnableCollider();

        endedByBlock = false;

        float maxSpeed = moveSpeedCellsPerSec * Mathf.Max(0.01f, moveSpeedMultiplier) * grid.cellSize;
        float accel = moveAccelerationCellsPerSec2 * grid.cellSize;
        float decel = moveDecelerationCellsPerSec2 * grid.cellSize;
        float targetDist = totalLen + GetDestroyOutsideBoardDistance();

        while (true)
        {
            if (!moveForever && movingOffset >= targetDist)
                break;

            float desiredSpeed = GetDesiredSpeed(maxSpeed, targetDist - movingOffset);
            if (smoothMovement)
            {
                float changeRate = currentMoveSpeed < desiredSpeed ? accel : decel;
                currentMoveSpeed = Mathf.MoveTowards(currentMoveSpeed, desiredSpeed, changeRate * Time.deltaTime);
            }
            else
            {
                currentMoveSpeed = maxSpeed;
            }

            float step = currentMoveSpeed * Time.deltaTime;
            float nextOffset = moveForever
                ? movingOffset + step
                : Mathf.Min(movingOffset + step, targetDist);

            if (blockIfAhead)
            {
                if (IsBlockedStep(movingOffset, nextOffset))
                {
                    yield return HandleBlockedMove(nextOffset);
                    yield break;
                }

            }

            movingOffset = nextOffset;

            // Visual mỗi frame
            RebuildVisualOnly_Internal();

            if (!destroyAfterMove && poly != null && poly.enabled)
            {
                if (Time.time >= _nextColliderRebuildTime)
                {
                    float hz = Mathf.Max(1f, colliderRebuildHzWhileMoving);
                    _nextColliderRebuildTime = Time.time + (1f / hz);
                    RebuildColliderOnly_Internal();
                }
            }

            if (!moveForever && movingOffset >= targetDist) break;
            yield return null;
        }

        isMoving = false;
        currentMoveSpeed = 0f;

        RebuildVisualAndCollider();

        if (destroyAfterMove && !endedByBlock)
        {
            yield return new WaitForSeconds(destroyDelay);
            Destroy(destroyRoot ? destroyRoot.gameObject : gameObject);
        }
    }

    IEnumerator HandleBlockedMove(float blockedOffset)
    {
        endedByBlock = true;

        float visibleBlockedOffset = Mathf.Max(movingOffset, blockedOffset);
        movingOffset = visibleBlockedOffset;
        RebuildVisualAndCollider();

        SetBlockedOutline(true);
        PlayHeadAnim3_OnBlock();

        if (!blockedPenaltyConsumed)
        {
            blockedPenaltyConsumed = true;
            GameManager.Instance?.LoseHeart();
        }

        if (returnCR != null) StopCoroutine(returnCR);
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

    IEnumerator ReturnRoutine(float from, float to)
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
                float changeRate = currentReturnSpeed < desiredSpeed ? accel : decel;
                currentReturnSpeed = Mathf.MoveTowards(currentReturnSpeed, desiredSpeed, changeRate * Time.deltaTime);
            }
            else
            {
                currentReturnSpeed = maxReturnSpeed;
            }

            movingOffset = Mathf.MoveTowards(movingOffset, to, currentReturnSpeed * Time.deltaTime);

            RebuildVisualOnly_Internal();

            if (poly != null && poly.enabled)
            {
                if (Time.time >= _nextColliderRebuildTime)
                {
                    float hz = Mathf.Max(1f, colliderRebuildHzWhileMoving);
                    _nextColliderRebuildTime = Time.time + (1f / hz);
                    RebuildColliderOnly_Internal();
                }
            }

            yield return null;
        }

        movingOffset = to;
        currentReturnSpeed = 0f;

        SetBlockedOutline(false);
        RebuildVisualAndCollider();

        EnableCollider();
    }

    float GetDesiredSpeed(float maxSpeed, float remainingDistance)
    {
        if (!smoothMovement)
            return maxSpeed;

        float easeDistance = Mathf.Max(0.01f, smoothMoveDistanceCells) * (grid != null ? grid.cellSize : 1f);
        float minSpeed = Mathf.Max(0.01f, maxSpeed * Mathf.Clamp01(minMoveSpeedRatio));

        float startFactor = Smooth01(movingOffset / easeDistance);
        float endFactor = 1f;

        if (!moveForever)
            endFactor = Smooth01(Mathf.Max(0f, remainingDistance) / easeDistance);

        float speedFactor = Mathf.Min(startFactor, endFactor);
        return Mathf.Lerp(minSpeed, maxSpeed, speedFactor);
    }

    static float Smooth01(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    // ===================== BUILD PATH =====================

    void BakeBasePath()
    {
        basePtsLocal = null;
        cum = null;
        cornerS = null;
        totalLen = 0f;

        if (!grid || turnCells == null || turnCells.Count < 2) return;

        var cells = ExpandCellsByStep(turnCells);
        if (cells.Count < 2) return;

        var raw = new List<Vector3>(cells.Count);
        for (int i = 0; i < cells.Count; i++)
        {
            Vector3 pw = grid.CellToWorld(cells[i]);
            pw.z = 0f;

            Vector3 pl = transform.InverseTransformPoint(pw);
            pl.z = 0f;

            raw.Add(pl);
        }

        raw = RemoveConsecutiveDuplicates(raw, 1e-6f);
        if (raw.Count < 2) return;

        float cs = grid.cellSize;
        float r = Mathf.Clamp(cornerRadiusCells, 0f, 0.49f) * cs;

        var smoothed = new List<Vector3>(raw.Count * 3);
        smoothed.Add(raw[0]);

        for (int i = 1; i < raw.Count - 1; i++)
        {
            Vector3 A = raw[i - 1];
            Vector3 B = raw[i];
            Vector3 C = raw[i + 1];

            Vector3 d1 = (B - A);
            Vector3 d2 = (C - B);

            float len1 = d1.magnitude;
            float len2 = d2.magnitude;

            if (len1 < 1e-6f || len2 < 1e-6f)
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

            if ((smoothed[smoothed.Count - 1] - P).sqrMagnitude > 1e-10f)
                smoothed.Add(P);

            for (int s = 1; s <= cornerSegments; s++)
            {
                float u = (float)s / cornerSegments;
                Vector3 pt = (1 - u) * (1 - u) * P + 2 * (1 - u) * u * B + u * u * Q;
                smoothed.Add(pt);
            }
        }

        smoothed.Add(raw[raw.Count - 1]);
        smoothed = RemoveConsecutiveDuplicates(smoothed, 1e-6f);
        if (smoothed.Count < 2) return;

        basePtsLocal = smoothed;

        cum = BuildCum(basePtsLocal);
        totalLen = cum[cum.Count - 1];

        cornerS = new List<float>();
        for (int i = 1; i < raw.Count - 1; i++)
        {
            if (IsTurn(raw[i - 1], raw[i], raw[i + 1]))
            {
                float sCorner = ProjectToArcLength(basePtsLocal, cum, raw[i]);
                cornerS.Add(sCorner);
            }
        }

        movingOffset = 0f;
        CacheHeadAxesFromLastSegment();
    }

    static bool IsTurn(Vector3 A, Vector3 B, Vector3 C)
    {
        Vector3 d1 = (B - A);
        Vector3 d2 = (C - B);
        if (d1.sqrMagnitude < 1e-10f || d2.sqrMagnitude < 1e-10f) return false;
        d1.Normalize(); d2.Normalize();
        return Vector3.Dot(d1, d2) < 0.999f;
    }

    // ===================== VISUAL BUILD (OPTIMIZED, NO ALLOC) =====================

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

    void RebuildVisualOnly_Internal()
    {
        if (!grid || basePtsLocal == null || basePtsLocal.Count < 2)
        {
            ClearMeshOnly();
            return;
        }

        float cs = grid.cellSize;

        int sampleCount = Mathf.Max(2, Mathf.CeilToInt((totalLen / cs) * samplesPerCell));
        if (maxSampleCount > 0) sampleCount = Mathf.Min(sampleCount, maxSampleCount);

        EnsureTempArrays(sampleCount);
        EnsureCenterBuffers(sampleCount);

        float amp = amplitudeCells * cs;
        float waveLen = Mathf.Max(0.0001f, wavelengthCells * cs);
        float maxAmp = 0.35f * cs;
        float phi = uniformWave ? uniformPhase : phase;

        Vector3 gridOrigin = grid.CellToWorld(new Vector2Int(0, 0));
        gridOrigin.z = 0f;

        // centerWorld (NO new array)
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (sampleCount == 1) ? 0f : (float)i / (sampleCount - 1);
            float s = t * totalLen;
            float s2 = s + movingOffset;

            Vector3 pl = PointAtExtended(basePtsLocal, cum, s2);
            pl.z = 0f;
            Vector3 pw = transform.TransformPoint(pl);
            pw.z = 0f;

            _centerWorldBuf[i] = pw;
        }

        ComputeSmoothFrames(_centerWorldBuf, tangents, normals);

        // wave
        for (int i = 0; i < sampleCount; i++)
        {
            float t = (sampleCount == 1) ? 0f : (float)i / (sampleCount - 1);
            float s = t * totalLen;
            float s2 = s + movingOffset;

            float protectW = CornerProtectWeight_ByCornerS(s2, cs);

            float cw = 0f;
            if (i > 0 && i < sampleCount - 1)
                cw = CornerWeight(tangents[i - 1], tangents[i + 1], cornerSharpness);

            float cornerW = Mathf.Max(protectW, cw);
            float ampUsed = Mathf.Lerp(amp, amp * cornerAmpMul, cornerW);
            float tailW = TailWaveDampWeight(s, cs);
            float tailAmpMul = TailWaveAmpMul(cs);
            ampUsed = Mathf.Lerp(ampUsed, ampUsed * tailAmpMul, tailW);

            float axT = Mathf.Abs(tangents[i].x);
            float ayT = Mathf.Abs(tangents[i].y);
            bool isVertical = (ayT >= axT);

            float waveCoord = isVertical
                ? (_centerWorldBuf[i].y - gridOrigin.y)
                : (_centerWorldBuf[i].x - gridOrigin.x);

            float w = Mathf.Sin((2f * Mathf.PI / waveLen) * waveCoord + phi) * ampUsed;
            w = Mathf.Clamp(w, -maxAmp, maxAmp);

            waveArr[i] = w;
        }

        if (waveSmoothIters > 0)
            Smooth1D(waveArr, waveSmoothIters);

        // centerLocal (NO new array)
        for (int i = 0; i < sampleCount; i++)
        {
            float axT = Mathf.Abs(tangents[i].x);
            float ayT = Mathf.Abs(tangents[i].y);
            bool isVertical = (ayT >= axT);

            Vector3 nWorld = isVertical ? Vector3.right : Vector3.up;

            Vector3 pW = _centerWorldBuf[i] + nWorld * waveArr[i];
            pW.z = 0f;

            Vector3 pL = transform.InverseTransformPoint(pW);
            pL.z = 0f;

            _centerLocalBuf[i] = pL;
        }

        BuildRibbonMesh(_centerLocalBuf, sampleCount, mesh, ref verts, ref uvs, ref tris, ref colors, lineWidth);

        if (blockedOutlineActive)
            RebuildBlockedOutlineOnly_Internal();
        else
            ClearBlockedOutlineOnly();

        UpdateHeadAtEnd_NoWave();
    }

    void RebuildColliderOnly_Internal()
    {
        if (!poly) return;
        if (_centerLocalBuf == null || _bufN < 2)
        {
            poly.pathCount = 0;
            return;
        }

        // Build collider from current visual centerline
        BuildPolygonColliderFromRibbon(_centerLocalBuf, _bufN);
    }

    void EnsureCenterBuffers(int n)
    {
        if (_centerWorldBuf == null || _centerWorldBuf.Length != n) _centerWorldBuf = new Vector3[n];
        if (_centerLocalBuf == null || _centerLocalBuf.Length != n) _centerLocalBuf = new Vector3[n];
        _bufN = n;
    }

    void EnsureTempArrays(int n)
    {
        if (waveArr == null || waveArr.Length != n) waveArr = new float[n];
        if (tangents == null || tangents.Length != n) tangents = new Vector2[n];
        if (normals == null || normals.Length != n) normals = new Vector2[n];
    }

    float CornerProtectWeight_ByCornerS(float s2, float cs)
    {
        if (cornerS == null || cornerS.Count == 0) return 0f;

        float protect = Mathf.Max(0f, cornerProtectCells) * cs;
        if (protect <= 1e-6f) return 0f;

        float best = float.MaxValue;
        for (int i = 0; i < cornerS.Count; i++)
        {
            float d = Mathf.Abs(s2 - cornerS[i]);
            if (d < best) best = d;
        }

        if (best >= protect) return 0f;

        float x = 1f - (best / protect);
        float k = Mathf.Max(0.05f, cornerProtectCurve);
        return Mathf.Pow(x, k);
    }

    float TailWaveDampWeight(float s, float cs)
    {
        if (!dampTailWaveWhileMoving || !isMoving) return 0f;

        float shortLineW = ShortLineTailBoost01(cs);
        float baseLen = Mathf.Max(0.01f, movingTailWaveLengthCells) * cs;
        float boostedLen = Mathf.Max(baseLen, totalLen * 0.7f);
        float dampLen = Mathf.Lerp(baseLen, boostedLen, shortLineW);
        if (totalLen > 1e-6f)
            dampLen = Mathf.Min(totalLen, dampLen);

        if (s >= dampLen) return 0f;

        float x = 1f - (s / dampLen);
        return Smooth01(x);
    }

    float TailWaveAmpMul(float cs)
    {
        float ampMul = Mathf.Clamp01(movingTailWaveAmpMul);
        float shortLineW = ShortLineTailBoost01(cs);
        return Mathf.Lerp(ampMul, Mathf.Min(ampMul, 0.18f), shortLineW);
    }

    float ShortLineTailBoost01(float cs)
    {
        float shortLenRef = Mathf.Max(0.01f, cs) * 4f;
        if (shortLenRef <= 1e-6f) return 0f;
        return 1f - Mathf.Clamp01(totalLen / shortLenRef);
    }

    // ===================== MESH =====================

    void RebuildBlockedOutlineOnly_Internal()
    {
        if (!showBlockedOutline || !blockedOutlineActive || outlineMesh == null || outlineMeshRenderer == null)
        {
            ClearBlockedOutlineOnly();
            return;
        }

        float width = lineWidth + Mathf.Max(0.01f, blockedOutlineExtraWidth);
        if (outlineMaterialInstance != null)
            outlineMaterialInstance.color = blockedOutlineColor;

        BuildRibbonMesh(_centerLocalBuf, _bufN, outlineMesh, ref outlineVerts, ref outlineUvs, ref outlineTris, ref outlineColors, width);

        SyncOutlineSorting();
        outlineMeshRenderer.enabled = true;
    }

    void BuildRibbonMesh(Vector3[] center, int n, Mesh targetMesh, ref Vector3[] meshVerts, ref Vector2[] meshUvs, ref int[] meshTris, ref Color32[] meshColors, float width)
    {
        if (targetMesh == null) return;
        if (n < 2)
        {
            targetMesh.Clear(false);
            return;
        }

        float halfW = Mathf.Max(0.001f, width * 0.5f);
        float capR = halfW * Mathf.Max(0.01f, startCapRadiusMul);

        int capSeg = (roundStartCap ? Mathf.Max(2, startCapSegments) : 0);

        int capVert = roundStartCap ? (1 + (capSeg + 1)) : 0;
        int vCount = n * 2 + capVert;

        int tCount = (n - 1) * 6 + (roundStartCap ? capSeg * 3 : 0);

        if (meshVerts == null || meshVerts.Length != vCount) meshVerts = new Vector3[vCount];
        if (meshUvs == null || meshUvs.Length != vCount) meshUvs = new Vector2[vCount];
        if (meshTris == null || meshTris.Length != tCount) meshTris = new int[tCount];
        if (meshColors == null || meshColors.Length != vCount) meshColors = new Color32[vCount];

        if (cumLen == null || cumLen.Length != n) cumLen = new float[n];
        float total = 0f;
        cumLen[0] = 0f;
        for (int i = 1; i < n; i++)
        {
            total += Vector3.Distance(center[i - 1], center[i]);
            cumLen[i] = total;
        }
        float invTotal = (total > 1e-6f) ? 1f / total : 0f;

        float cs = (grid ? grid.cellSize : 1f);
        float fadeLenW = Mathf.Max(0.0001f, fadeStartLengthCells * cs);

        for (int i = 0; i < n; i++)
        {
            Vector3 dir;
            if (i == 0) dir = center[1] - center[0];
            else if (i == n - 1) dir = center[n - 1] - center[n - 2];
            else dir = center[i + 1] - center[i - 1];

            if (dir.sqrMagnitude < 1e-10f) dir = Vector3.right;
            else dir.Normalize();

            Vector3 nrm = new Vector3(-dir.y, dir.x, 0f);

            int vi = i * 2;
            meshVerts[vi + 0] = center[i] - nrm * halfW;
            meshVerts[vi + 1] = center[i] + nrm * halfW;

            float u = cumLen[i] * invTotal;
            meshUvs[vi + 0] = new Vector2(u, 0f);
            meshUvs[vi + 1] = new Vector2(u, 1f);

            float a01 = 1f;
            if (startFade && fadeStartLengthCells > 0.0001f)
            {
                float x = Mathf.Clamp01(cumLen[i] / fadeLenW);
                x = Mathf.Pow(x, Mathf.Max(0.01f, fadeCurve));
                a01 = Mathf.Lerp(fadeStartAlpha, 1f, x);
            }

            byte aByte = (byte)Mathf.Clamp(Mathf.RoundToInt(a01 * 255f), 0, 255);
            meshColors[vi + 0] = new Color32(255, 255, 255, aByte);
            meshColors[vi + 1] = new Color32(255, 255, 255, aByte);
        }

        int ti = 0;
        for (int i = 0; i < n - 1; i++)
        {
            int a = i * 2;
            int b = a + 1;
            int c = a + 2;
            int d = a + 3;

            meshTris[ti++] = a; meshTris[ti++] = c; meshTris[ti++] = b;
            meshTris[ti++] = b; meshTris[ti++] = c; meshTris[ti++] = d;
        }

        if (roundStartCap)
        {
            Vector3 t0 = center[1] - center[0];
            if (t0.sqrMagnitude < 1e-10f) t0 = Vector3.right;
            else t0.Normalize();

            Vector3 n0 = new Vector3(-t0.y, t0.x, 0f);

            int capBase = n * 2;

            meshVerts[capBase] = center[0];
            meshUvs[capBase] = new Vector2(0f, 0.5f);

            byte capA = (byte)Mathf.Clamp(Mathf.RoundToInt((startFade ? fadeStartAlpha : 1f) * 255f), 0, 255);
            meshColors[capBase] = new Color32(255, 255, 255, capA);

            for (int s = 0; s <= capSeg; s++)
            {
                float a = Mathf.Lerp(Mathf.PI * 0.5f, -Mathf.PI * 0.5f, (float)s / capSeg);
                Vector3 p = center[0] + (-t0 * Mathf.Cos(a) + n0 * Mathf.Sin(a)) * capR;

                int idx = capBase + 1 + s;
                meshVerts[idx] = p;
                meshUvs[idx] = new Vector2(0f, 0.5f);
                meshColors[idx] = new Color32(255, 255, 255, capA);
            }

            for (int s = 0; s < capSeg; s++)
            {
                int cIdx = capBase;
                int p0 = capBase + 1 + s;
                int p1 = capBase + 1 + (s + 1);

                meshTris[ti++] = cIdx;
                meshTris[ti++] = p0;
                meshTris[ti++] = p1;
            }
        }

        targetMesh.Clear(false);
        targetMesh.vertices = meshVerts;
        targetMesh.uv = meshUvs;
        targetMesh.triangles = meshTris;
        targetMesh.colors32 = meshColors;

        // Giữ nguyên behaviour: vẫn RecalculateBounds để renderer/collider sorting ổn định.
        // (Nếu muốn tối ưu thêm, có thể bỏ hoặc tự set bounds, nhưng dễ ảnh hưởng hiển thị.)
        targetMesh.RecalculateBounds();
    }

    void BuildPolygonColliderFromRibbon(Vector3[] center, int n)
    {
        if (!poly) return;

        if (n < 2)
        {
            poly.pathCount = 0;
            return;
        }

        float halfW = Mathf.Max(0.001f, lineWidth * 0.5f);

        EnsureTempArrays(n);
        ComputeSmoothFrames(center, tangents, normals);

        bool cap = roundStartCap;
        int capSeg = cap ? Mathf.Max(2, startCapSegments) : 0;
        float capR = halfW * Mathf.Max(0.01f, startCapRadiusMul);

        int skip0 = cap ? 1 : 0;

        int leftCount = n - skip0;
        int rightCount = n - skip0;
        int capCount = cap ? (capSeg + 1) : 0;

        int total = capCount + leftCount + rightCount;
        if (total < 3)
        {
            poly.pathCount = 0;
            return;
        }

        var path = new Vector2[total];
        int k = 0;

        if (cap)
        {
            Vector2 t0 = tangents[0];
            if (t0.sqrMagnitude < 1e-8f) t0 = (Vector2)(center[1] - center[0]);
            t0 = SafeNormalize(t0);

            Vector2 n0 = normals[0];
            if (n0.sqrMagnitude < 1e-8f) n0 = new Vector2(-t0.y, t0.x);
            n0 = SafeNormalize(n0);

            Vector2 c0 = (Vector2)center[0];

            for (int s = 0; s <= capSeg; s++)
            {
                float a = Mathf.Lerp(Mathf.PI * 0.5f, -Mathf.PI * 0.5f, (float)s / capSeg);
                Vector2 p = c0 + (-t0 * Mathf.Cos(a) + n0 * Mathf.Sin(a)) * capR;
                path[k++] = p;
            }
        }

        for (int i = skip0; i < n; i++)
        {
            Vector3 nrm = new Vector3(normals[i].x, normals[i].y, 0f);
            Vector3 left = center[i] - nrm * halfW;
            path[k++] = new Vector2(left.x, left.y);
        }

        for (int i = n - 1; i >= skip0; i--)
        {
            Vector3 nrm = new Vector3(normals[i].x, normals[i].y, 0f);
            Vector3 right = center[i] + nrm * halfW;
            path[k++] = new Vector2(right.x, right.y);
        }

        if (k != total) System.Array.Resize(ref path, k);

        poly.pathCount = 1;
        poly.SetPath(0, path);
        poly.isTrigger = true;
    }

    void ClearMeshOnly()
    {
        if (mesh) mesh.Clear(false);
        ClearBlockedOutlineOnly();
    }

    void ClearMeshAndCollider()
    {
        ClearMeshOnly();
        if (poly) poly.pathCount = 0;
    }

    // ===================== BLOCK / COLLISION =====================

    bool IsBlockedStep(float fromOffset, float toOffset)
    {
        if (basePtsLocal == null || basePtsLocal.Count < 2) return false;

        float cs = grid.cellSize;

        Vector3 p0L = PointAtExtended(basePtsLocal, cum, totalLen + fromOffset);
        Vector3 p1L = PointAtExtended(basePtsLocal, cum, totalLen + toOffset);

        Vector3 p0 = transform.TransformPoint(p0L);
        Vector3 p1 = transform.TransformPoint(p1L);

        p0.z = 0f; p1.z = 0f;

        Vector2 dir = (p1 - p0);
        float dist = dir.magnitude;
        if (dist < 1e-6f) return false;
        dir /= dist;

        float probeDist = Mathf.Max(0.01f, probeAheadCells) * cs;
        float radius = Mathf.Max(0.01f, lineWidth * probeRadiusMul);

        var filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.layerMask = lineLayerMask;
        if (filter.layerMask.value == 0)
            filter.layerMask = ~0;
        filter.useTriggers = true;

        float castDist = Mathf.Max(probeDist, dist + probeDist);
        int hitCount = Physics2D.CircleCast(p0, radius, dir, filter, _hitsBuf, castDist);

        for (int i = 0; i < hitCount; i++)
        {
            var h = _hitsBuf[i];
            if (!h.collider) continue;
            if (h.collider == poly) continue;
            if (h.collider.transform.IsChildOf(transform)) continue;
            return true;
        }

        return IsBlockedByOtherLineGeometry(p0, dir, castDist, radius);
    }

    bool IsBlockedByOtherLineGeometry(Vector2 sweepStart, Vector2 dir, float castDist, float radius)
    {
        GridWavyLineMesh[] lines = FindObjectsOfType<GridWavyLineMesh>();
        if (lines == null || lines.Length == 0) return false;

        Vector2 sweepEnd = sweepStart + dir * castDist;

        for (int i = 0; i < lines.Length; i++)
        {
            GridWavyLineMesh other = lines[i];
            if (other == null || other == this) continue;
            if (!other.isActiveAndEnabled) continue;
            if (other.transform.IsChildOf(transform)) continue;

            float combinedRadius = radius + Mathf.Max(0.01f, other.lineWidth * 0.5f);
            float combinedRadiusSq = combinedRadius * combinedRadius;

            if (other._centerWorldBuf != null && other._bufN >= 2)
            {
                for (int p = 1; p < other._bufN; p++)
                {
                    Vector2 a = other._centerWorldBuf[p - 1];
                    Vector2 b = other._centerWorldBuf[p];
                    if (SegmentDistanceSq(sweepStart, sweepEnd, a, b) <= combinedRadiusSq)
                        return true;
                }
                continue;
            }

            if (other.basePtsLocal == null || other.cum == null || other.basePtsLocal.Count < 2)
                continue;

            float otherCellSize = other.grid != null ? other.grid.cellSize : Mathf.Max(0.01f, grid.cellSize);
            int sampleCount = Mathf.Max(2, Mathf.CeilToInt((other.totalLen / Mathf.Max(0.01f, otherCellSize)) * other.samplesPerCell));
            if (other.maxSampleCount > 0) sampleCount = Mathf.Min(sampleCount, other.maxSampleCount);

            Vector2 prev = other.GetCenterWorldAtNormalized(0f);
            for (int p = 1; p < sampleCount; p++)
            {
                float t = (float)p / (sampleCount - 1);
                Vector2 cur = other.GetCenterWorldAtNormalized(t);
                if (SegmentDistanceSq(sweepStart, sweepEnd, prev, cur) <= combinedRadiusSq)
                    return true;
                prev = cur;
            }
        }

        return false;
    }

    Vector2 GetCenterWorldAtNormalized(float t)
    {
        float s = Mathf.Clamp01(t) * totalLen + movingOffset;
        Vector3 p = PointAtExtended(basePtsLocal, cum, s);
        p = transform.TransformPoint(p);
        return new Vector2(p.x, p.y);
    }

    static float SegmentDistanceSq(Vector2 a0, Vector2 a1, Vector2 b0, Vector2 b1)
    {
        if (SegmentsIntersect(a0, a1, b0, b1))
            return 0f;

        float d0 = PointSegmentDistanceSq(a0, b0, b1);
        float d1 = PointSegmentDistanceSq(a1, b0, b1);
        float d2 = PointSegmentDistanceSq(b0, a0, a1);
        float d3 = PointSegmentDistanceSq(b1, a0, a1);
        return Mathf.Min(Mathf.Min(d0, d1), Mathf.Min(d2, d3));
    }

    static bool SegmentsIntersect(Vector2 a0, Vector2 a1, Vector2 b0, Vector2 b1)
    {
        const float eps = 1e-6f;
        float d1 = Cross(a1 - a0, b0 - a0);
        float d2 = Cross(a1 - a0, b1 - a0);
        float d3 = Cross(b1 - b0, a0 - b0);
        float d4 = Cross(b1 - b0, a1 - b0);

        if (Mathf.Abs(d1) <= eps && IsPointOnSegment(b0, a0, a1)) return true;
        if (Mathf.Abs(d2) <= eps && IsPointOnSegment(b1, a0, a1)) return true;
        if (Mathf.Abs(d3) <= eps && IsPointOnSegment(a0, b0, b1)) return true;
        if (Mathf.Abs(d4) <= eps && IsPointOnSegment(a1, b0, b1)) return true;

        return ((d1 > eps && d2 < -eps) || (d1 < -eps && d2 > eps)) &&
               ((d3 > eps && d4 < -eps) || (d3 < -eps && d4 > eps));
    }

    static bool IsPointOnSegment(Vector2 p, Vector2 a, Vector2 b)
    {
        const float eps = 1e-5f;
        return p.x >= Mathf.Min(a.x, b.x) - eps &&
               p.x <= Mathf.Max(a.x, b.x) + eps &&
               p.y >= Mathf.Min(a.y, b.y) - eps &&
               p.y <= Mathf.Max(a.y, b.y) + eps;
    }

    static float PointSegmentDistanceSq(Vector2 p, Vector2 a, Vector2 b)
    {
        Vector2 ab = b - a;
        float lenSq = Vector2.Dot(ab, ab);
        if (lenSq <= 1e-8f)
            return (p - a).sqrMagnitude;

        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
        Vector2 closest = a + ab * t;
        return (p - closest).sqrMagnitude;
    }

    static float Cross(Vector2 a, Vector2 b)
    {
        return a.x * b.y - a.y * b.x;
    }

    // ===================== HELPERS =====================

    static Vector2 SafeNormalize(Vector2 v)
    {
        float m = v.magnitude;
        return (m < 1e-6f) ? Vector2.right : (v / m);
    }

    static void ComputeSmoothFrames(Vector3[] center, Vector2[] tangents, Vector2[] normals)
    {
        int n = center.Length;
        if (n < 2) return;

        Vector2 prevN = Vector2.up;

        for (int i = 0; i < n; i++)
        {
            Vector2 t;
            if (i == 0) t = (Vector2)(center[1] - center[0]);
            else if (i == n - 1) t = (Vector2)(center[n - 1] - center[n - 2]);
            else t = (Vector2)(center[i + 1] - center[i - 1]);

            t = SafeNormalize(t);

            Vector2 nPerp = new Vector2(-t.y, t.x);
            if (Vector2.Dot(nPerp, prevN) < 0f) nPerp = -nPerp;

            tangents[i] = t;
            normals[i] = nPerp;
            prevN = nPerp;
        }
    }

    static float CornerWeight(Vector2 tPrev, Vector2 tNext, float sharpness = 2.0f)
    {
        float d = Mathf.Clamp(Vector2.Dot(tPrev, tNext), -1f, 1f);
        float w = 1f - Mathf.InverseLerp(1f, 0.0f, d);
        return Mathf.Pow(w, Mathf.Max(0.01f, sharpness));
    }

    static void Smooth1D(float[] a, int iters = 2)
    {
        int n = a.Length;
        if (n < 3) return;

        float[] tmp = new float[n];

        for (int k = 0; k < iters; k++)
        {
            tmp[0] = a[0];
            tmp[n - 1] = a[n - 1];

            for (int i = 1; i < n - 1; i++)
                tmp[i] = (a[i - 1] + a[i] * 2f + a[i + 1]) * 0.25f;

            for (int i = 0; i < n; i++) a[i] = tmp[i];
        }
    }

    static List<Vector3> RemoveConsecutiveDuplicates(List<Vector3> pts, float eps = 1e-6f)
    {
        if (pts == null || pts.Count == 0) return pts;

        float eps2 = eps * eps;
        var clean = new List<Vector3>(pts.Count);
        clean.Add(pts[0]);

        for (int i = 1; i < pts.Count; i++)
        {
            if ((pts[i] - clean[clean.Count - 1]).sqrMagnitude > eps2)
                clean.Add(pts[i]);
        }
        return clean;
    }

    static List<Vector2Int> ExpandCellsByStep(List<Vector2Int> turns)
    {
        var outCells = new List<Vector2Int>();
        if (turns == null || turns.Count == 0) return outCells;

        outCells.Add(turns[0]);

        for (int i = 1; i < turns.Count; i++)
        {
            Vector2Int a = turns[i - 1];
            Vector2Int b = turns[i];

            Vector2Int d = b - a;
            int sx = d.x == 0 ? 0 : (d.x > 0 ? 1 : -1);
            int sy = d.y == 0 ? 0 : (d.y > 0 ? 1 : -1);

            while (a != b)
            {
                if (a.x != b.x) a.x += sx;
                else if (a.y != b.y) a.y += sy;

                if (outCells[outCells.Count - 1] != a)
                    outCells.Add(a);
            }
        }

        return outCells;
    }

    static List<float> BuildCum(List<Vector3> pts)
    {
        var c = new List<float>(pts.Count);
        c.Add(0f);
        float acc = 0f;
        for (int i = 1; i < pts.Count; i++)
        {
            acc += Vector3.Distance(pts[i - 1], pts[i]);
            c.Add(acc);
        }
        return c;
    }

    static Vector3 PointAtExtended(List<Vector3> pts, List<float> c, float dist)
    {
        if (pts == null || pts.Count == 0) return Vector3.zero;
        if (dist <= 0f) return pts[0];

        float total = c[c.Count - 1];
        if (dist >= total)
        {
            Vector3 last = pts[pts.Count - 1];
            Vector3 prev = pts[pts.Count - 2];
            Vector3 dir = (last - prev);
            if (dir.sqrMagnitude < 1e-8f) dir = Vector3.right;
            dir.Normalize();

            float extra = dist - total;
            return last + dir * extra;
        }

        int lo = 0, hi = c.Count - 1;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) >> 1;
            if (c[mid] < dist) lo = mid;
            else hi = mid;
        }

        float segLen = Mathf.Max(0.0001f, c[hi] - c[lo]);
        float tt = (dist - c[lo]) / segLen;
        return Vector3.Lerp(pts[lo], pts[hi], tt);
    }

    static float ProjectToArcLength(List<Vector3> pts, List<float> cum, Vector3 worldPoint)
    {
        float bestS = 0f;
        float bestD2 = float.MaxValue;

        for (int i = 0; i < pts.Count - 1; i++)
        {
            Vector3 a = pts[i];
            Vector3 b = pts[i + 1];
            Vector3 ab = b - a;
            float ab2 = ab.sqrMagnitude;
            if (ab2 < 1e-10f) continue;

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

        return bestS;
    }

    void CacheHeadAxesFromLastSegment()
    {
        headAxisReady = false;
        if (turnCells == null || turnCells.Count < 2 || grid == null) return;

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
            headForwardAxisW = (d.x >= 0) ? Vector3.right : Vector3.left;
        else
            headForwardAxisW = (d.y >= 0) ? Vector3.up : Vector3.down;

        bool forwardIsVertical = Mathf.Abs(headForwardAxisW.y) > 0.5f;
        headSideAxisW = forwardIsVertical ? Vector3.right : Vector3.up;

        headAxisReady = true;
    }

    void EnableCollider()
    {
        if (!poly) return;
        poly.enabled = true;

        // stop coroutine cũ để không có nhiều cái cùng set idle1
        if (_handleAnimCR != null) StopCoroutine(_handleAnimCR);
        _handleAnimCR = StartCoroutine(HandleAnim(2f));
    }

    void DisableCollider()
    {
        if (!poly) return;
        poly.enabled = false;
    }

    IEnumerator HandleAnim(float time)
    {
        yield return new WaitForSeconds(time);

        // dùng safe setter để không cắt idle3
        SetBaseAnimSafe("idle1", true);
    }


    void EraseSelf()
    {
        if (isMoving) return;
        if (registeredToGM && GameManager.Instance != null)
        {
            GameManager.Instance.UnregisterLine();
            registeredToGM = false;
        }

        Destroy(destroyRoot ? destroyRoot.gameObject : gameObject);
    }

    public bool TryGetPreviewPathWorld(out Vector3[] worldPoints)
    {
        worldPoints = null;

        if (basePtsLocal == null || basePtsLocal.Count < 2 || cum == null || cum.Count < 2 || grid == null)
            return false;

        Vector3 endLocal = PointAtExtended(basePtsLocal, cum, totalLen + movingOffset);
        Vector3 endWorld = transform.TransformPoint(endLocal);
        endWorld.z = 0f;

        Vector3 aL = basePtsLocal[basePtsLocal.Count - 2];
        Vector3 bL = basePtsLocal[basePtsLocal.Count - 1];

        Vector3 aW = transform.TransformPoint(aL);
        Vector3 bW = transform.TransformPoint(bL);

        Vector3 dir = (bW - aW);
        dir.z = 0f;

        if (dir.sqrMagnitude < 1e-8f)
            dir = headForwardAxisW;
        dir.Normalize();

        float length = GetDestroyOutsideBoardDistance();

        worldPoints = new Vector3[2];
        worldPoints[0] = endWorld;
        worldPoints[1] = endWorld + dir * length;

        return true;
    }

    public bool CanExitWithoutBlock_ForHint()
    {
        if (isMoving) return false;
        if (basePtsLocal == null || basePtsLocal.Count < 2) return false;
        if (!grid) return false;

        Vector3 endLocal = PointAtExtended(basePtsLocal, cum, totalLen + movingOffset);
        Vector3 endWorld = transform.TransformPoint(endLocal);
        endWorld.z = 0f;

        Vector3 aL = basePtsLocal[basePtsLocal.Count - 2];
        Vector3 bL = basePtsLocal[basePtsLocal.Count - 1];

        Vector3 aW = transform.TransformPoint(aL);
        Vector3 bW = transform.TransformPoint(bL);

        Vector2 dir = (Vector2)(bW - aW);
        float mag = dir.magnitude;

        if (mag < 1e-6f)
            return true;

        dir /= mag;

        float cs = grid.cellSize;
        float castDist = GetDestroyOutsideBoardDistance();

        float radius = Mathf.Max(0.01f, lineWidth * probeRadiusMul);

        var filter = new ContactFilter2D();
        filter.useLayerMask = true;
        filter.layerMask = lineLayerMask;
        if (filter.layerMask.value == 0)
            filter.layerMask = ~0;
        filter.useTriggers = true;

        int hitCount = Physics2D.CircleCast(endWorld, radius, dir, filter, _hitsBuf, castDist);

        for (int i = 0; i < hitCount; i++)
        {
            var h = _hitsBuf[i];
            if (!h.collider) continue;
            if (h.collider == poly) continue;
            if (h.collider.transform.IsChildOf(transform)) continue;
            return false;
        }

        return true;
    }

    public void SetHintHighlight(bool on)
    {
        if (!meshRenderer) return;

        if (_headRenderer == null && head != null)
            _headRenderer = head.GetComponent<Renderer>();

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
                _headRenderer.sortingOrder = _hintHeadSortBackup;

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
            Vector3 center = poly.bounds.center;
            center.z = 0f;
            return center;
        }

        Vector3 fallback = transform.position;
        fallback.z = 0f;
        return fallback;
    }

    void PlayHeadAnim3_OnBlock()
    {
        if (head == null || head.AnimationState == null) return;

        var anim = head.Skeleton?.Data?.FindAnimation("idle3");
        float dur = (anim != null) ? anim.Duration : 0.5f;

        _animLock = true;
        _animLockUntil = Time.time + dur;

        if (_handleAnimCR != null) StopCoroutine(_handleAnimCR);
        _handleAnimCR = null;

        head.AnimationState.SetAnimation(0, "idle3", false);
        head.AnimationState.AddAnimation(0, "idle1", true, 0f);

        StartCoroutine(ReleaseAnimLockAfter(dur + 0.05f));
    }

    IEnumerator ReleaseAnimLockAfter(float t)
    {
        yield return new WaitForSeconds(t);
        _animLock = false;
    }


    void SetBaseAnimSafe(string animName, bool loop)
    {
        if (head == null || head.AnimationState == null) return;

        // Nếu đang khóa (idle3 đang chạy) thì bỏ qua set idle2/idle1
        if (_animLock && Time.time < _animLockUntil) return;

        head.AnimationState.SetAnimation(0, animName, loop);
    }

    void OnBlockedNowOrDuringMove()
    {
        // đảm bảo idle3 luôn được ưu tiên
        SetBlockedOutline(true);
        PlayHeadAnim3_OnBlock();

        // giữ đúng logic game hiện tại
        EnableCollider();

        // CHỈ TRỪ HEART 1 LẦN CHO MỖI LINE
        if (!blockedPenaltyConsumed)
        {
            blockedPenaltyConsumed = true;
            GameManager.Instance?.LoseHeart();
        }
    }

    float GetDestroyOutsideBoardDistance()
    {
        if (!grid) return DestroyOutsideBoardCells;
        return Mathf.Max(0.1f, DestroyOutsideBoardCells) * grid.cellSize;
    }

    void EnsureOutlineVisualObjects()
    {
        if (outlineMeshFilter == null || outlineMeshRenderer == null)
        {
            Transform child = transform.Find("BlockedOutline");
            GameObject go;

            if (child != null)
            {
                go = child.gameObject;
            }
            else
            {
                go = new GameObject("BlockedOutline");
                go.transform.SetParent(transform, false);
                go.transform.localPosition = Vector3.zero;
                go.transform.localRotation = Quaternion.identity;
                go.transform.localScale = Vector3.one;
            }

            outlineMeshFilter = go.GetComponent<MeshFilter>();
            if (!outlineMeshFilter) outlineMeshFilter = go.AddComponent<MeshFilter>();

            outlineMeshRenderer = go.GetComponent<MeshRenderer>();
            if (!outlineMeshRenderer) outlineMeshRenderer = go.AddComponent<MeshRenderer>();
        }

        if (outlineMesh == null)
        {
            outlineMesh = new Mesh();
            outlineMesh.name = "GridWavyLineBlockedOutline";
            outlineMesh.MarkDynamic();
        }

        outlineMeshFilter.sharedMesh = outlineMesh;

        Material baseMaterial = material != null ? material : meshRenderer != null ? meshRenderer.sharedMaterial : null;
        if (outlineMaterialInstance == null)
        {
            if (baseMaterial != null)
                outlineMaterialInstance = new Material(baseMaterial);
            else
                outlineMaterialInstance = new Material(Shader.Find("Sprites/Default"));
        }

        outlineMaterialInstance.color = blockedOutlineColor;
        outlineMeshRenderer.sharedMaterial = outlineMaterialInstance;
        SyncOutlineSorting();
        outlineMeshRenderer.enabled = false;
    }

    void SyncOutlineSorting()
    {
        if (outlineMeshRenderer == null || meshRenderer == null) return;

        outlineMeshRenderer.sortingLayerID = meshRenderer.sortingLayerID;
        outlineMeshRenderer.sortingOrder = meshRenderer.sortingOrder - 1;
    }

    void SetBlockedOutline(bool on)
    {
        blockedOutlineActive = showBlockedOutline && on;

        if (outlineMeshRenderer == null || outlineMesh == null)
            return;

        if (!blockedOutlineActive)
        {
            ClearBlockedOutlineOnly();
            return;
        }

        SyncOutlineSorting();
        if (_centerLocalBuf != null && _bufN >= 2)
            RebuildBlockedOutlineOnly_Internal();
    }

    void ClearBlockedOutlineOnly()
    {
        if (outlineMesh != null)
            outlineMesh.Clear(false);

        if (outlineMeshRenderer != null)
            outlineMeshRenderer.enabled = false;
    }


}
