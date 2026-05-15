using System.Collections;
using UnityEngine;

public class CameraZoomController : MonoBehaviour
{
    [Header("Targets")]
    [SerializeField] private Camera cam;

    [Header("Sizes")]
    [SerializeField] private float paddingWorld = 1.5f;
    [SerializeField] private float gameplaySize = 7f;
    [SerializeField] private float playOverviewSize = 9f;
    [SerializeField] private float playCenterSize = 5f;
    [SerializeField] private float overviewMin = 4f;   
    [SerializeField] private float overviewMax = 12f;  


    [Header("Timing")]
    [SerializeField] private float overviewDuration = 0.45f;
    [SerializeField] private float overviewHoldSeconds = 0.15f;
    [SerializeField] private float duration = 1.0f;
    [SerializeField] private AnimationCurve ease = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Return To Origin")]
    [SerializeField] private bool captureOriginOnFirstUse = true;
    [SerializeField] private float returnDelay = 0f;
    [SerializeField] private float returnDuration = 0.6f;
    [SerializeField] private AnimationCurve returnEase = AnimationCurve.EaseInOut(0, 0, 1, 1);


    public bool IsZooming { get; private set; }

    private float overviewSize;
    private Vector3 overviewPos;

    // Origin (gốc)
    private bool originCaptured;
    private Vector3 originPos;
    private float originSize;

    private Coroutine zoomCR;

    void Reset()
    {
        cam = GetComponent<Camera>();
    }

    private void CaptureOriginIfNeeded()
    {
        if (!cam) cam = Camera.main;
        if (!cam) return;

        if (!originCaptured)
        {
            originPos = cam.transform.position;
            originSize = cam.orthographicSize;
            originCaptured = true;
        }
    }

    /// <summary>
    /// Snap camera để nhìn bao quát level.
    /// </summary>
    public void SnapToOverviewOf(Transform levelRoot)
    {
        if (!cam) cam = Camera.main;
        if (!cam || levelRoot == null) return;

        CaptureOriginIfNeeded();
        CalculateOverview(levelRoot);

        cam.transform.position = overviewPos;
        cam.orthographicSize = overviewSize;
    }

    void CalculateOverview(Transform levelRoot)
    {
        var b = CalcBounds(levelRoot);
        CalculateOverview(b);
    }

    void CalculateOverview(Bounds b)
    {
        overviewPos = new Vector3(b.center.x, b.center.y, cam.transform.position.z);

        float aspect = cam.aspect;
        float needHalfH = b.extents.y;
        float needHalfW = b.extents.x / Mathf.Max(0.0001f, aspect);

        overviewSize = Mathf.Max(needHalfH, needHalfW) + paddingWorld;
        overviewSize = Mathf.Max(overviewSize, playCenterSize + 0.75f);
        overviewSize = Mathf.Clamp(overviewSize, overviewMin, overviewMax);
    }


    /// <summary>
    /// Zoom từ overview về gameplay size. Có thể giữ camera tại tâm board hoặc trả về gốc.
    /// </summary>
    public IEnumerator ZoomFromOverviewToGameplayCR(bool returnToOriginAfter = false)
    {
        if (!cam) cam = Camera.main;
        if (!cam) yield break;

        // Bắt tay với BoardPanController để tránh tranh quyền điều khiển camera
        var pan = cam.GetComponent<BoardPanController>();
        if (pan != null) pan.Lock(true);

        // Đảm bảo có gốc (originPos, originSize)
        CaptureOriginIfNeeded();

        IsZooming = true;

        // ===== 1) Zoom overview -> gameplay =====
        {
            float t = 0f;
            float startSize = cam.orthographicSize;
            Vector3 startPos = cam.transform.position;

            float endSize = playCenterSize;
            Vector3 endPos = new Vector3(overviewPos.x, overviewPos.y, cam.transform.position.z);

            while (t < 1f)
            {
                t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
                float k = ease.Evaluate(Mathf.Clamp01(t));

                cam.orthographicSize = Mathf.Lerp(startSize, endSize, k);
                cam.transform.position = Vector3.Lerp(startPos, endPos, k);

                yield return null;
            }

            cam.orthographicSize = endSize;
            cam.transform.position = endPos;
        }

        IsZooming = false;

        // ===== 2) Delay (nếu có) =====
        if (returnDelay > 0f)
            yield return new WaitForSecondsRealtime(returnDelay);

        if (returnToOriginAfter)
        {
            yield return ReturnToOriginCR();
        }

        if (pan != null)
        {
            pan.SyncToCurrentCameraAsOrigin();
            pan.Lock(false);
        }
    }

    public IEnumerator PlayFullBoardThenGameplayCR(Transform levelRoot, bool returnToOriginAfter = false)
    {
        if (!cam) cam = Camera.main;
        if (!cam || levelRoot == null) yield break;

        var pan = cam.GetComponent<BoardPanController>();
        if (pan != null) pan.Lock(true);

        CaptureOriginIfNeeded();
        CalculateOverview(levelRoot);

        IsZooming = true;

        float targetOverviewSize = Mathf.Clamp(playOverviewSize, overviewMin, overviewMax);
        float targetCenterSize = Mathf.Max(0.01f, playCenterSize);

        yield return AnimateCameraCR(
            cam.transform.position,
            cam.orthographicSize,
            overviewPos,
            targetOverviewSize,
            overviewDuration
        );

        if (overviewHoldSeconds > 0f)
            yield return new WaitForSecondsRealtime(overviewHoldSeconds);

        Vector3 centerPos = new Vector3(overviewPos.x, overviewPos.y, cam.transform.position.z);
        yield return AnimateCameraCR(
            cam.transform.position,
            cam.orthographicSize,
            centerPos,
            targetCenterSize,
            duration
        );

        IsZooming = false;

        if (returnToOriginAfter)
        {
            yield return ReturnToOriginCR();
        }

        if (pan != null)
        {
            pan.SyncToCurrentCameraAsOrigin();
            pan.Lock(false);
        }
    }

    public IEnumerator PlayCurrentSceneBoardCR(bool returnToOriginAfter = false)
    {
        if (!cam) cam = Camera.main;
        if (!cam) yield break;

        Bounds b;
        if (!TryGetCurrentBoardBounds(out b))
            yield break;

        var pan = cam.GetComponent<BoardPanController>();
        if (pan != null) pan.Lock(true);

        CaptureOriginIfNeeded();
        CalculateOverview(b);

        IsZooming = true;

        float targetOverviewSize = Mathf.Clamp(playOverviewSize, overviewMin, overviewMax);
        float targetCenterSize = Mathf.Max(0.01f, playCenterSize);

        yield return AnimateCameraCR(
            cam.transform.position,
            cam.orthographicSize,
            overviewPos,
            targetOverviewSize,
            overviewDuration
        );

        if (overviewHoldSeconds > 0f)
            yield return new WaitForSecondsRealtime(overviewHoldSeconds);

        Vector3 centerPos = new Vector3(overviewPos.x, overviewPos.y, cam.transform.position.z);
        yield return AnimateCameraCR(
            cam.transform.position,
            cam.orthographicSize,
            centerPos,
            targetCenterSize,
            duration
        );

        IsZooming = false;

        if (returnToOriginAfter)
        {
            yield return ReturnToOriginCR();
        }

        if (pan != null)
        {
            pan.SyncToCurrentCameraAsOrigin();
            pan.Lock(false);
        }
    }

    bool TryGetCurrentBoardBounds(out Bounds bounds)
    {
        bool hasBounds = false;
        bounds = new Bounds(Vector3.zero, Vector3.zero);

        GridWavyLineMesh[] lines = FindObjectsOfType<GridWavyLineMesh>();
        for (int i = 0; i < lines.Length; i++)
        {
            GridWavyLineMesh line = lines[i];
            if (line == null || !line.isActiveAndEnabled) continue;

            EncapsulateBounds(line.GetComponentsInChildren<Renderer>(true), ref bounds, ref hasBounds);
            EncapsulateBounds(line.GetComponentsInChildren<Collider2D>(true), ref bounds, ref hasBounds);

            if (!hasBounds)
            {
                bounds = new Bounds(line.transform.position, Vector3.one);
                hasBounds = true;
            }
        }

        if (hasBounds)
            return true;

        GridManager grid = FindObjectOfType<GridManager>();
        if (grid != null)
        {
            bounds = CalcBounds(grid.transform);
            return true;
        }

        return false;
    }

    static void EncapsulateBounds(Renderer[] renderers, ref Bounds bounds, ref bool hasBounds)
    {
        if (renderers == null) return;

        for (int i = 0; i < renderers.Length; i++)
        {
            if (renderers[i] == null || !renderers[i].enabled) continue;
            if (!hasBounds)
            {
                bounds = renderers[i].bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(renderers[i].bounds);
            }
        }
    }

    static void EncapsulateBounds(Collider2D[] colliders, ref Bounds bounds, ref bool hasBounds)
    {
        if (colliders == null) return;

        for (int i = 0; i < colliders.Length; i++)
        {
            if (colliders[i] == null || !colliders[i].enabled) continue;
            if (!hasBounds)
            {
                bounds = colliders[i].bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(colliders[i].bounds);
            }
        }
    }

    IEnumerator AnimateCameraCR(Vector3 startPos, float startSize, Vector3 endPos, float endSize, float seconds)
    {
        float t = 0f;
        float safeSeconds = Mathf.Max(0.01f, seconds);

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / safeSeconds;
            float k = ease.Evaluate(Mathf.Clamp01(t));

            cam.orthographicSize = Mathf.Lerp(startSize, endSize, k);
            cam.transform.position = Vector3.Lerp(startPos, endPos, k);

            yield return null;
        }

        cam.orthographicSize = endSize;
        cam.transform.position = endPos;
    }


    /// <summary>
    /// Trả camera về gốc (position + size).
    /// </summary>
    public IEnumerator ReturnToOriginCR()
    {
        if (!cam) cam = Camera.main;
        if (!cam) yield break;
        if (!originCaptured) yield break;

        IsZooming = true;

        float t = 0f;
        float startSize = cam.orthographicSize;
        Vector3 startPos = cam.transform.position;

        float endSize = originSize;
        Vector3 endPos = new Vector3(originPos.x, originPos.y, cam.transform.position.z);

        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / Mathf.Max(0.01f, returnDuration);
            float k = returnEase.Evaluate(Mathf.Clamp01(t));

            cam.orthographicSize = Mathf.Lerp(startSize, endSize, k);
            cam.transform.position = Vector3.Lerp(startPos, endPos, k);

            yield return null;
        }

        cam.orthographicSize = endSize;
        cam.transform.position = endPos;

        // ===== QUAN TRỌNG: đồng bộ lại BoardPanController =====
        var pan = cam.GetComponent<BoardPanController>();
        if (pan != null)
            pan.SyncToCurrentCameraAsOrigin(true);

        IsZooming = false;
    }


    /// <summary>
    /// Nếu bạn muốn cập nhật gốc thủ công (ví dụ đổi scene / đổi camera setup).
    /// </summary>
    public void ForceSetOriginNow()
    {
        originCaptured = false;
        CaptureOriginIfNeeded();
    }

    private Bounds CalcBounds(Transform root)
    {
        var rs = root.GetComponentsInChildren<Renderer>(true);
        if (rs.Length > 0)
        {
            var b = rs[0].bounds;
            for (int i = 1; i < rs.Length; i++) b.Encapsulate(rs[i].bounds);
            return b;
        }

        var cs = root.GetComponentsInChildren<Collider2D>(true);
        if (cs.Length > 0)
        {
            var b = cs[0].bounds;
            for (int i = 1; i < cs.Length; i++) b.Encapsulate(cs[i].bounds);
            return b;
        }

        return new Bounds(root.position, Vector3.one * 5f);
    }

    // Helper nếu bạn muốn gọi kiểu "PlayZoom(levelRoot)"
    public void PlayZoomSequence(Transform levelRoot, bool returnToOriginAfter = false)
    {
        if (zoomCR != null) StopCoroutine(zoomCR);
        zoomCR = StartCoroutine(PlayFullBoardThenGameplayCR(levelRoot, returnToOriginAfter));
    }
}
