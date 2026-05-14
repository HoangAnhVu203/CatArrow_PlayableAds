using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class BoardPanController : MonoBehaviour
{
	[Header("Camera")]
	[SerializeField]
	private Camera cam;

	[Header("Enable")]
	public bool enablePan = true;

	[Header("Clamp (world offset from start)")]
	public Vector2 maxOffset = new Vector2(3.5f, 6f);

	[Header("Smoothing")]
	[Range(0f, 30f)]
	public float follow = 18f;

	[Range(0f, 30f)]
	public float inertia = 10f;

	[Header("Drag")]
	[SerializeField]
	private float dragStartThresholdPx = 12f;

	[Header("Block Pan When Touching Line")]
	[SerializeField]
	private LayerMask blockPanMask;

	[Header("Zoom (Orthographic)")]
	[SerializeField]
	private bool enableZoom = true;

	[SerializeField]
	private float zoomSpeedMouse = 2f;

	[SerializeField]
	private float zoomSpeedPinch = 0.01f;

	[SerializeField]
	private float zoomLerp = 20f;

	[SerializeField]
	private float fitMargin = 0.25f;

	[SerializeField]
	private float maxZoomInMultiplier = 1f;

	private Vector3 camStartPos;

	private Vector3 camTargetPos;

	private bool dragging;

	private bool pendingDrag;

	private Vector2 pressScreenPos;

	private Vector2 lastScreenPos;

	private Vector3 velocity;

	private bool blockThisPress;

	private float orthoInitial;

	private float orthoMinFit;

	private float orthoMaxIn;

	private float orthoTarget;

	private float orthoMaxOut;

	private bool pinching;

	private float lastPinchDist;

	private static readonly List<RaycastResult> _uiHits = new List<RaycastResult>(32);

	public bool IsLocked { get; private set; }

	private void Awake()
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if (!cam)
		{
			base.enabled = false;
			return;
		}
		camStartPos = cam.transform.position;
		camTargetPos = camStartPos;
		if (cam.orthographic)
		{
			orthoTarget = cam.orthographicSize;
		}
		SetupZoomLimits();
	}

	private void OnEnable()
	{
		if ((bool)cam && cam.orthographic)
		{
			if (orthoTarget <= 0f)
			{
				orthoTarget = cam.orthographicSize;
			}
			SetupZoomLimits();
		}
	}

	private void Start()
	{
		SyncToCurrentCameraAsOrigin();
	}

	public void Lock(bool v)
	{
		IsLocked = v;
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam && v)
		{
			camTargetPos = cam.transform.position;
			camStartPos = camTargetPos;
			velocity = Vector3.zero;
			dragging = false;
			pendingDrag = false;
			blockThisPress = false;
			pinching = false;
			if (cam.orthographic)
			{
				orthoTarget = cam.orthographicSize;
			}
		}
	}

	private void Update()
	{
		if (!cam || IsLocked)
		{
			return;
		}
		ApplyZoomOnly();
		if (!enablePan)
		{
			ApplyCameraFollowOnly();
			return;
		}
		ApplyCameraFollowOnly();
		ApplyInertia();
		if (Input.GetMouseButtonDown(0))
		{
			BeginDrag(Input.mousePosition);
		}
		else if (Input.GetMouseButton(0))
		{
			Drag(Input.mousePosition);
		}
		else if (Input.GetMouseButtonUp(0))
		{
			EndDrag();
		}
		if (Input.touchCount > 0)
		{
			Touch t = Input.GetTouch(0);
			if (t.phase == TouchPhase.Began)
			{
				BeginDrag(t.position);
			}
			else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
			{
				Drag(t.position);
			}
			else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
			{
				EndDrag();
			}
		}
	}

	private void ApplyZoomOnly()
	{
		if (enableZoom && cam.orthographic)
		{
			HandleZoom();
			cam.orthographicSize = Mathf.Lerp(cam.orthographicSize, orthoTarget, 1f - Mathf.Exp((0f - zoomLerp) * Time.unscaledDeltaTime));
		}
	}

	private void ApplyCameraFollowOnly()
	{
		cam.transform.position = Vector3.Lerp(cam.transform.position, camTargetPos, 1f - Mathf.Exp((0f - follow) * Time.unscaledDeltaTime));
	}

	private void ApplyInertia()
	{
		if (!dragging && !(velocity.sqrMagnitude <= 0.0001f))
		{
			camTargetPos += velocity * Time.unscaledDeltaTime;
			velocity = Vector3.Lerp(velocity, Vector3.zero, 1f - Mathf.Exp((0f - inertia) * Time.unscaledDeltaTime));
			camTargetPos = ClampCamToStart(camTargetPos);
		}
	}

	private void SetupZoomLimits()
	{
		if ((bool)cam && cam.orthographic)
		{
			orthoInitial = cam.orthographicSize;
			float aspect = cam.aspect;
			float halfW = maxOffset.x + fitMargin;
			float halfH = maxOffset.y + fitMargin;
			float needSizeForWidth = halfW / Mathf.Max(0.0001f, aspect);
			float needSizeForHeight = halfH;
			orthoMinFit = Mathf.Max(needSizeForWidth, needSizeForHeight);
			orthoMaxIn = orthoInitial / Mathf.Max(0.0001f, maxZoomInMultiplier);
			orthoMaxOut = Mathf.Max(orthoInitial, orthoMinFit);
			orthoTarget = Mathf.Clamp(orthoTarget, orthoMaxIn, orthoMaxOut);
		}
	}

	private void HandleZoom()
	{
		if (!cam || !cam.orthographic)
		{
			return;
		}
		Vector2 anyPos = GetAnyPointerPos();
		if (IsPointerBlockedByUI(anyPos))
		{
			pinching = false;
			return;
		}
		if (Input.touchCount >= 2)
		{
			Touch t0 = Input.GetTouch(0);
			Touch t1 = Input.GetTouch(1);
			if (t0.phase != TouchPhase.Ended && t0.phase != TouchPhase.Canceled && t1.phase != TouchPhase.Ended && t1.phase != TouchPhase.Canceled)
			{
				Vector2 p0 = t0.position;
				Vector2 p1 = t1.position;
				float dist = Vector2.Distance(p0, p1);
				if (!pinching)
				{
					pinching = true;
					lastPinchDist = dist;
				}
				else
				{
					float delta = dist - lastPinchDist;
					lastPinchDist = dist;
					orthoTarget -= delta * zoomSpeedPinch;
					orthoTarget = Mathf.Clamp(orthoTarget, orthoMaxIn, orthoMinFit);
				}
				blockThisPress = true;
				pendingDrag = false;
				dragging = false;
				velocity = Vector3.zero;
				return;
			}
		}
		pinching = false;
		float scroll = Input.mouseScrollDelta.y;
		if (Mathf.Abs(scroll) > 0.01f)
		{
			orthoTarget -= scroll * 0.01f * zoomSpeedMouse;
			orthoTarget = Mathf.Clamp(orthoTarget, orthoMaxIn, orthoMinFit);
		}
	}

	private Vector2 GetAnyPointerPos()
	{
		if (Input.touchCount > 0)
		{
			return Input.GetTouch(0).position;
		}
		if (Input.mousePresent)
		{
			return Input.mousePosition;
		}
		return Vector2.zero;
	}

	public void ZoomToFitPanArea()
	{
		if ((bool)cam && cam.orthographic)
		{
			SetupZoomLimits();
			orthoTarget = orthoMinFit;
		}
	}

	public void ZoomToInitial()
	{
		if ((bool)cam && cam.orthographic)
		{
			SetupZoomLimits();
			orthoTarget = Mathf.Clamp(orthoInitial, orthoMaxIn, orthoMinFit);
		}
	}

	private void BeginDrag(Vector2 screenPos)
	{
		if (!pinching && !IsPointerBlockedByUI(screenPos))
		{
			blockThisPress = false;
			pendingDrag = true;
			dragging = false;
			pressScreenPos = screenPos;
			lastScreenPos = screenPos;
			velocity = Vector3.zero;
		}
	}

	private void Drag(Vector2 screenPos)
	{
		if (blockThisPress || pinching)
		{
			return;
		}
		if (pendingDrag && !dragging)
		{
			float dist = (screenPos - pressScreenPos).magnitude;
			if (dist < dragStartThresholdPx)
			{
				return;
			}
			dragging = true;
			pendingDrag = false;
			lastScreenPos = screenPos;
		}
		if (dragging)
		{
			Vector2 dScreen = screenPos - lastScreenPos;
			lastScreenPos = screenPos;
			Vector3 dWorld = ScreenDeltaToWorldDelta(dScreen);
			camTargetPos -= dWorld;
			camTargetPos = ClampCamToStart(camTargetPos);
			float dt = Mathf.Max(0.0001f, Time.unscaledDeltaTime);
			Vector3 v = -dWorld / dt;
			velocity = Vector3.Lerp(velocity, v, 0.25f);
		}
	}

	private Vector3 ScreenDeltaToWorldDelta(Vector2 dScreen)
	{
		float size = cam.orthographicSize;
		float worldPerPixelY = 2f * size / Mathf.Max(1f, Screen.height);
		float worldPerPixelX = worldPerPixelY * cam.aspect;
		return new Vector3(dScreen.x * worldPerPixelX, dScreen.y * worldPerPixelY, 0f);
	}

	private void EndDrag()
	{
		pendingDrag = false;
		dragging = false;
		blockThisPress = false;
	}

	private bool IsPointerBlockedByUI(Vector2 screenPos)
	{
		if (EventSystem.current == null)
		{
			return false;
		}
		PointerEventData ped = new PointerEventData(EventSystem.current)
		{
			position = screenPos
		};
		_uiHits.Clear();
		EventSystem.current.RaycastAll(ped, _uiHits);
		return _uiHits.Count > 0;
	}

	private bool IsPointerBlockedByWorld(Vector2 screenPos)
	{
		if (!cam)
		{
			return false;
		}
		Ray ray = cam.ScreenPointToRay(screenPos);
		RaycastHit2D hit = Physics2D.GetRayIntersection(ray, float.PositiveInfinity);
		return hit.collider != null && IsInLayerMask(hit.collider.gameObject.layer, blockPanMask);
	}

	private static bool IsInLayerMask(int layer, LayerMask mask)
	{
		return (mask.value & (1 << layer)) != 0;
	}

	private Vector3 ClampCamToStart(Vector3 p)
	{
		Vector3 cameraOffset = p - camStartPos;
		cameraOffset.x = Mathf.Clamp(cameraOffset.x, 0f - maxOffset.x, maxOffset.x);
		cameraOffset.y = Mathf.Clamp(cameraOffset.y, 0f - maxOffset.y, maxOffset.y);
		return camStartPos + cameraOffset;
	}

	public void Recenter()
	{
		camTargetPos = camStartPos;
		velocity = Vector3.zero;
	}

	public float GetDistanceFromCenter()
	{
		return (cam.transform.position - camStartPos).magnitude;
	}

	public void SyncToCurrentCameraAsOrigin(bool zeroVelocity = true)
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam)
		{
			camStartPos = cam.transform.position;
			camTargetPos = camStartPos;
			if (zeroVelocity)
			{
				velocity = Vector3.zero;
			}
			dragging = (pendingDrag = false);
			blockThisPress = false;
			pinching = false;
			if (cam.orthographic)
			{
				orthoTarget = cam.orthographicSize;
				SetupZoomLimits();
			}
		}
	}

	public void SetTargetPosition(Vector3 worldPos, bool setAsOrigin = false)
	{
		if ((bool)cam)
		{
			worldPos.z = cam.transform.position.z;
			camTargetPos = worldPos;
			if (setAsOrigin)
			{
				camStartPos = camTargetPos;
				velocity = Vector3.zero;
			}
		}
	}

	public void SnapTo(Vector3 worldPos, bool alsoSetAsOrigin = true)
	{
		if (!cam)
		{
			cam = Camera.main;
		}
		if ((bool)cam)
		{
			worldPos.z = cam.transform.position.z;
			cam.transform.position = worldPos;
			camTargetPos = worldPos;
			if (alsoSetAsOrigin)
			{
				camStartPos = worldPos;
			}
			velocity = Vector3.zero;
			dragging = (pendingDrag = false);
			blockThisPress = false;
			pinching = false;
		}
	}
}
