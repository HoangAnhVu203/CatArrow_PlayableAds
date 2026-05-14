using UnityEngine;

namespace Spine.Unity.Examples
{
	[ExecuteAlways]
	[RequireComponent(typeof(SkeletonUtilityBone))]
	public class SkeletonUtilityGroundConstraint : SkeletonUtilityConstraint
	{
		[Tooltip("LayerMask for what objects to raycast against")]
		public LayerMask groundMask;

		[Tooltip("Use 2D")]
		public bool use2D = false;

		[Tooltip("Uses SphereCast for 3D mode and CircleCast for 2D mode")]
		public bool useRadius = false;

		[Tooltip("The Radius")]
		public float castRadius = 0.1f;

		[Tooltip("How high above the target bone to begin casting from")]
		public float castDistance = 5f;

		[Tooltip("X-Axis adjustment")]
		public float castOffset = 0f;

		[Tooltip("Y-Axis adjustment")]
		public float groundOffset = 0f;

		[Tooltip("How fast the target IK position adjusts to the ground. Use smaller values to prevent snapping")]
		public float adjustSpeed = 5f;

		private Vector3 rayOrigin;

		private Vector3 rayDir = new Vector3(0f, -1f, 0f);

		private float hitY;

		private float lastHitY;

		protected override void OnEnable()
		{
			base.OnEnable();
			lastHitY = base.transform.position.y;
		}

		public override void DoUpdate()
		{
			rayOrigin = base.transform.position + new Vector3(castOffset, castDistance, 0f);
			float positionScale = hierarchy.PositionScale;
			float adjustDistanceThisFrame = adjustSpeed * positionScale * Time.deltaTime;
			hitY = float.MinValue;
			if (use2D)
			{
				RaycastHit2D hit2 = ((!useRadius) ? Physics2D.Raycast(rayOrigin, rayDir, castDistance + groundOffset, groundMask) : Physics2D.CircleCast(rayOrigin, castRadius, rayDir, castDistance + groundOffset, groundMask));
				if (hit2.collider != null)
				{
					hitY = hit2.point.y + groundOffset;
					if (Application.isPlaying)
					{
						hitY = Mathf.MoveTowards(lastHitY, hitY, adjustDistanceThisFrame);
					}
				}
				else if (Application.isPlaying)
				{
					hitY = Mathf.MoveTowards(lastHitY, base.transform.position.y, adjustDistanceThisFrame);
				}
			}
			else
			{
				bool validHit = false;
				if ((!useRadius) ? Physics.Raycast(rayOrigin, rayDir, out var hit, castDistance + groundOffset, groundMask) : Physics.SphereCast(rayOrigin, castRadius, rayDir, out hit, castDistance + groundOffset, groundMask))
				{
					hitY = hit.point.y + groundOffset;
					if (Application.isPlaying)
					{
						hitY = Mathf.MoveTowards(lastHitY, hitY, adjustDistanceThisFrame);
					}
				}
				else if (Application.isPlaying)
				{
					hitY = Mathf.MoveTowards(lastHitY, base.transform.position.y, adjustDistanceThisFrame);
				}
			}
			Vector3 v = base.transform.position;
			v.y = Mathf.Clamp(v.y, Mathf.Min(lastHitY, hitY), float.MaxValue);
			base.transform.position = v;
			bone.bone.X = base.transform.localPosition.x / hierarchy.PositionScale;
			bone.bone.Y = base.transform.localPosition.y / hierarchy.PositionScale;
			lastHitY = hitY;
		}

		private void OnDrawGizmos()
		{
			Vector3 hitEnd = rayOrigin + rayDir * Mathf.Min(castDistance, rayOrigin.y - hitY);
			Vector3 clearEnd = rayOrigin + rayDir * castDistance;
			Gizmos.DrawLine(rayOrigin, hitEnd);
			if (useRadius)
			{
				Gizmos.DrawLine(new Vector3(hitEnd.x - castRadius, hitEnd.y - groundOffset, hitEnd.z), new Vector3(hitEnd.x + castRadius, hitEnd.y - groundOffset, hitEnd.z));
				Gizmos.DrawLine(new Vector3(clearEnd.x - castRadius, clearEnd.y, clearEnd.z), new Vector3(clearEnd.x + castRadius, clearEnd.y, clearEnd.z));
			}
			Gizmos.color = Color.red;
			Gizmos.DrawLine(hitEnd, clearEnd);
		}
	}
}
