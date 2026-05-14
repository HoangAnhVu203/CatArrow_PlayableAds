using System.Collections;
using UnityEngine;

public class CameraZoomController : MonoBehaviour
{
	[Header("Targets")]
	[SerializeField]
	private Camera cam;

	[Header("Sizes")]
	[SerializeField]
	private float paddingWorld = 1.5f;

	[SerializeField]
	private float gameplaySize = 7f;

	[SerializeField]
	private float overviewMin = 4f;

	[SerializeField]
	private float overviewMax = 12f;

	[Header("Timing")]
	[SerializeField]
	private float duration = 1f;

	[SerializeField]
	private AnimationCurve ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	[Header("Return To Origin")]
	[SerializeField]
	private bool captureOriginOnFirstUse = true;

	[SerializeField]
	private float returnDelay = 0f;

	[SerializeField]
	private float returnDuration = 0.6f;

	[SerializeField]
	private AnimationCurve returnEase = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

	private float overviewSize;

	private Vector3 overviewPos;

	private bool originCaptured;

	private Vector3 originPos;

	private float originSize;

	private Coroutine zoomCR;

	public bool IsZooming { get; private set; }

	private void Reset()
	{
		cam = GetComponent<Camera>();
	}

	private void CaptureOriginIfNeeded()
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam && !originCaptured)
		{
			originPos = cam.transform.position;
			originSize = cam.orthographicSize;
			originCaptured = true;
		}
	}

	public void SnapToOverviewOf(Transform levelRoot)
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam && !(levelRoot == null))
		{
			CaptureOriginIfNeeded();
			Bounds b = CalcBounds(levelRoot);
			overviewPos = new Vector3(b.center.x, b.center.y, cam.transform.position.z);
			float aspect = cam.aspect;
			float needHalfH = b.extents.y;
			float needHalfW = b.extents.x / Mathf.Max(0.0001f, aspect);
			overviewSize = Mathf.Max(needHalfH, needHalfW) + paddingWorld;
			overviewSize = Mathf.Clamp(overviewSize, overviewMin, overviewMax);
			cam.transform.position = overviewPos;
			cam.orthographicSize = overviewSize;
		}
	}

	public IEnumerator ZoomFromOverviewToGameplayCR(bool returnToOriginAfter = true)
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam)
		{
			BoardPanController pan = cam.GetComponent<BoardPanController>();
			if (pan != null)
			{
				pan.Lock(true);
			}
			CaptureOriginIfNeeded();
			IsZooming = true;
			float t = 0f;
			float startSize = cam.orthographicSize;
			Vector3 startPos = cam.transform.position;
			float endSize = gameplaySize;
			Vector3 endPos = startPos;
			while (t < 1f)
			{
				t += Time.unscaledDeltaTime / Mathf.Max(0.01f, duration);
				float i = ease.Evaluate(Mathf.Clamp01(t));
				cam.orthographicSize = Mathf.Lerp(startSize, endSize, i);
				cam.transform.position = Vector3.Lerp(startPos, endPos, i);
				yield return null;
			}
			cam.orthographicSize = endSize;
			cam.transform.position = endPos;
			IsZooming = false;
			if (returnDelay > 0f)
			{
				yield return new WaitForSecondsRealtime(returnDelay);
			}
			yield return ReturnToOriginCR();
			if (pan != null)
			{
				pan.SyncToCurrentCameraAsOrigin();
				pan.Lock(false);
			}
		}
	}

	public IEnumerator ReturnToOriginCR()
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam && originCaptured)
		{
			IsZooming = true;
			float t = 0f;
			float startSize = cam.orthographicSize;
			Vector3 startPos = cam.transform.position;
			float endSize = originSize;
			Vector3 endPos = new Vector3(originPos.x, originPos.y, cam.transform.position.z);
			while (t < 1f)
			{
				t += Time.unscaledDeltaTime / Mathf.Max(0.01f, returnDuration);
				float i = returnEase.Evaluate(Mathf.Clamp01(t));
				cam.orthographicSize = Mathf.Lerp(startSize, endSize, i);
				cam.transform.position = Vector3.Lerp(startPos, endPos, i);
				yield return null;
			}
			cam.orthographicSize = endSize;
			cam.transform.position = endPos;
			BoardPanController pan = cam.GetComponent<BoardPanController>();
			if (pan != null)
			{
				pan.SyncToCurrentCameraAsOrigin();
			}
			IsZooming = false;
		}
	}

	public void ForceSetOriginNow()
	{
		originCaptured = false;
		CaptureOriginIfNeeded();
	}

	private Bounds CalcBounds(Transform root)
	{
		Renderer[] rs = root.GetComponentsInChildren<Renderer>(true);
		if (rs.Length != 0)
		{
			Bounds b = rs[0].bounds;
			for (int j = 1; j < rs.Length; j++)
			{
				b.Encapsulate(rs[j].bounds);
			}
			return b;
		}
		Collider2D[] cs = root.GetComponentsInChildren<Collider2D>(true);
		if (cs.Length != 0)
		{
			Bounds b2 = cs[0].bounds;
			for (int i = 1; i < cs.Length; i++)
			{
				b2.Encapsulate(cs[i].bounds);
			}
			return b2;
		}
		return new Bounds(root.position, Vector3.one * 5f);
	}

	public void PlayZoomSequence(Transform levelRoot, bool returnToOriginAfter = true)
	{
		if (zoomCR != null)
		{
			StopCoroutine(zoomCR);
		}
		SnapToOverviewOf(levelRoot);
		zoomCR = StartCoroutine(ZoomFromOverviewToGameplayCR(returnToOriginAfter));
	}
}
