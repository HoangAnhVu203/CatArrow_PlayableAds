using UnityEngine;
using UnityEngine.EventSystems;

public class Level_0 : MonoBehaviour
{
	[Header("References")]
	[SerializeField]
	private GameObject targetA;

	[SerializeField]
	private GameObject targetB;

	[SerializeField]
	private GameObject targetC;

	[Header("Layer")]
	[SerializeField]
	private LayerMask lineLayer;

	private Camera cam;

	private bool triggered;

	private void Awake()
	{
		cam = Camera.main;
	}

	private void Update()
	{
		if (!triggered)
		{
			if (Input.GetMouseButtonDown(0))
			{
				HandleClick(Input.mousePosition);
			}
			if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
			{
				HandleClick(Input.GetTouch(0).position);
			}
		}
	}

	private void HandleClick(Vector2 screenPos)
	{
		if (!(EventSystem.current != null) || !EventSystem.current.IsPointerOverGameObject())
		{
			Ray ray = cam.ScreenPointToRay(screenPos);
			RaycastHit2D hit = Physics2D.GetRayIntersection(ray, float.PositiveInfinity, lineLayer);
			if (!(hit.collider == null) && ((1 << hit.collider.gameObject.layer) & (int)lineLayer) != 0)
			{
				TriggerAction();
			}
		}
	}

	private void TriggerAction()
	{
		triggered = true;
		if (targetA != null)
		{
			targetA.SetActive(false);
		}
		if (targetB != null)
		{
			targetB.SetActive(false);
		}
		if (targetC != null)
		{
			targetC.SetActive(false);
		}
	}
}
