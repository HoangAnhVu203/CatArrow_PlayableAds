using UnityEngine;

namespace Spine.Unity.Examples
{
	public class DraggableTransform : MonoBehaviour
	{
		private Vector2 mousePreviousWorld;

		private Vector2 mouseDeltaWorld;

		private Camera mainCamera;

		private void Start()
		{
			mainCamera = Camera.main;
		}

		private void Update()
		{
			Vector2 mouseCurrent = Input.mousePosition;
			Vector2 mouseCurrentWorld = mainCamera.ScreenToWorldPoint(new Vector3(mouseCurrent.x, mouseCurrent.y, 0f - mainCamera.transform.position.z));
			mouseDeltaWorld = mouseCurrentWorld - mousePreviousWorld;
			mousePreviousWorld = mouseCurrentWorld;
		}

		private void OnMouseDrag()
		{
			base.transform.Translate(mouseDeltaWorld);
		}
	}
}
