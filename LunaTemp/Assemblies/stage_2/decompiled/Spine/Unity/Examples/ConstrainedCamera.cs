using UnityEngine;

namespace Spine.Unity.Examples
{
	public class ConstrainedCamera : MonoBehaviour
	{
		public Transform target;

		public Vector3 offset;

		public Vector3 min;

		public Vector3 max;

		public float smoothing = 5f;

		private void LateUpdate()
		{
			Vector3 goalPoint = target.position + offset;
			goalPoint.x = Mathf.Clamp(goalPoint.x, min.x, max.x);
			goalPoint.y = Mathf.Clamp(goalPoint.y, min.y, max.y);
			goalPoint.z = Mathf.Clamp(goalPoint.z, min.z, max.z);
			base.transform.position = Vector3.Lerp(base.transform.position, goalPoint, smoothing * Time.deltaTime);
		}
	}
}
