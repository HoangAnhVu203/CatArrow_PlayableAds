using System;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyFootplanter : MonoBehaviour
	{
		[Serializable]
		public class FootMovement
		{
			public AnimationCurve xMoveCurve;

			public AnimationCurve raiseCurve;

			public float maxRaise;

			public float minDistanceCompensate;

			public float maxDistanceCompensate;
		}

		[Serializable]
		public class Foot
		{
			public Vector2 worldPos;

			public float displacementFromCenter;

			public float distanceFromCenter;

			[Space]
			public float lerp;

			public Vector2 worldPosPrev;

			public Vector2 worldPosNext;

			public bool IsStepInProgress => lerp < 1f;

			public bool IsPrettyMuchDoneStepping => lerp > 0.7f;

			public void UpdateDistance(float centerOfGravityX)
			{
				displacementFromCenter = worldPos.x - centerOfGravityX;
				distanceFromCenter = Mathf.Abs(displacementFromCenter);
			}

			public void StartNewStep(float newDistance, float centerOfGravityX, float tentativeY, float footRayRaise, RaycastHit2D[] hits, Vector2 footSize)
			{
				lerp = 0f;
				worldPosPrev = worldPos;
				float newX = centerOfGravityX - newDistance;
				Vector2 origin = new Vector2(newX, tentativeY + footRayRaise);
				int hitCount = Physics2D.BoxCast(origin, footSize, 0f, Vector2.down, new ContactFilter2D
				{
					useTriggers = false
				}, hits);
				worldPosNext = ((hitCount > 0) ? hits[0].point : new Vector2(newX, tentativeY));
			}

			public void UpdateStepProgress(float deltaTime, float stepSpeed, float shuffleDistance, FootMovement forwardMovement, FootMovement backwardMovement)
			{
				if (IsStepInProgress)
				{
					lerp += deltaTime * stepSpeed;
					float strideSignedSize = worldPosNext.x - worldPosPrev.x;
					float strideSign = Mathf.Sign(strideSignedSize);
					float strideSize = Mathf.Abs(strideSignedSize);
					FootMovement movement = ((strideSign > 0f) ? forwardMovement : backwardMovement);
					worldPos.x = Mathf.Lerp(worldPosPrev.x, worldPosNext.x, movement.xMoveCurve.Evaluate(lerp));
					float groundLevel = Mathf.Lerp(worldPosPrev.y, worldPosNext.y, lerp);
					if (strideSize > shuffleDistance)
					{
						float strideSizeFootRaise = Mathf.Clamp(strideSize * 0.5f, 1f, 2f);
						worldPos.y = groundLevel + movement.raiseCurve.Evaluate(lerp) * movement.maxRaise * strideSizeFootRaise;
					}
					else
					{
						lerp += Time.deltaTime;
						worldPos.y = groundLevel;
					}
					if (lerp > 1f)
					{
						lerp = 1f;
					}
				}
			}

			public static float GetNewDisplacement(float otherLegDisplacementFromCenter, float comfyDistance, float minimumFootDistanceX, float maxNewStepDisplacement, FootMovement forwardMovement, FootMovement backwardMovement)
			{
				FootMovement movement = ((Mathf.Sign(otherLegDisplacementFromCenter) < 0f) ? forwardMovement : backwardMovement);
				float randomCompensate = UnityEngine.Random.Range(movement.minDistanceCompensate, movement.maxDistanceCompensate);
				float newDisplacement = otherLegDisplacementFromCenter * randomCompensate;
				if (Mathf.Abs(newDisplacement) > maxNewStepDisplacement || Mathf.Abs(otherLegDisplacementFromCenter) < minimumFootDistanceX)
				{
					newDisplacement = comfyDistance * Mathf.Sign(newDisplacement) * randomCompensate;
				}
				return newDisplacement;
			}
		}

		public float timeScale = 0.5f;

		[SpineBone("", "", true, false)]
		public string nearBoneName;

		[SpineBone("", "", true, false)]
		public string farBoneName;

		[Header("Settings")]
		public Vector2 footSize;

		public float footRayRaise = 2f;

		public float comfyDistance = 1f;

		public float centerOfGravityXOffset = -0.25f;

		public float feetTooFarApartThreshold = 3f;

		public float offBalanceThreshold = 1.4f;

		public float minimumSpaceBetweenFeet = 0.5f;

		public float maxNewStepDisplacement = 2f;

		public float shuffleDistance = 1f;

		public float baseLerpSpeed = 3.5f;

		public FootMovement forward;

		public FootMovement backward;

		[Header("Debug")]
		[SerializeField]
		private float balance;

		[SerializeField]
		private float distanceBetweenFeet;

		[SerializeField]
		protected Foot nearFoot;

		[SerializeField]
		protected Foot farFoot;

		private Skeleton skeleton;

		private Bone nearFootBone;

		private Bone farFootBone;

		private RaycastHit2D[] hits = new RaycastHit2D[1];

		public float Balance => balance;

		private void Start()
		{
			Time.timeScale = timeScale;
			Vector3 tpos = base.transform.position;
			nearFoot.worldPos = tpos;
			nearFoot.worldPos.x -= comfyDistance;
			nearFoot.worldPosPrev = (nearFoot.worldPosNext = nearFoot.worldPos);
			farFoot.worldPos = tpos;
			farFoot.worldPos.x += comfyDistance;
			farFoot.worldPosPrev = (farFoot.worldPosNext = farFoot.worldPos);
			SkeletonAnimation skeletonAnimation = GetComponent<SkeletonAnimation>();
			skeleton = skeletonAnimation.Skeleton;
			skeletonAnimation.UpdateLocal += UpdateLocal;
			nearFootBone = skeleton.FindBone(nearBoneName);
			farFootBone = skeleton.FindBone(farBoneName);
			nearFoot.lerp = 1f;
			farFoot.lerp = 1f;
		}

		private void UpdateLocal(ISkeletonAnimation animated)
		{
			Transform thisTransform = base.transform;
			Vector2 thisTransformPosition = thisTransform.position;
			float centerOfGravityX = thisTransformPosition.x + centerOfGravityXOffset;
			nearFoot.UpdateDistance(centerOfGravityX);
			farFoot.UpdateDistance(centerOfGravityX);
			balance = nearFoot.displacementFromCenter + farFoot.displacementFromCenter;
			distanceBetweenFeet = Mathf.Abs(nearFoot.worldPos.x - farFoot.worldPos.x);
			bool isTooOffBalance = Mathf.Abs(balance) > offBalanceThreshold;
			bool isFeetTooFarApart = distanceBetweenFeet > feetTooFarApartThreshold;
			if (isFeetTooFarApart || isTooOffBalance)
			{
				Foot stepFoot;
				Foot otherFoot;
				if (nearFoot.distanceFromCenter > farFoot.distanceFromCenter)
				{
					stepFoot = nearFoot;
					otherFoot = farFoot;
				}
				else
				{
					stepFoot = farFoot;
					otherFoot = nearFoot;
				}
				if (!stepFoot.IsStepInProgress && otherFoot.IsPrettyMuchDoneStepping)
				{
					float newDisplacement = Foot.GetNewDisplacement(otherFoot.displacementFromCenter, comfyDistance, minimumSpaceBetweenFeet, maxNewStepDisplacement, forward, backward);
					stepFoot.StartNewStep(newDisplacement, centerOfGravityX, thisTransformPosition.y, footRayRaise, hits, footSize);
				}
			}
			float deltaTime = Time.deltaTime;
			float stepSpeed = baseLerpSpeed;
			stepSpeed += (Mathf.Abs(balance) - 0.6f) * 2.5f;
			nearFoot.UpdateStepProgress(deltaTime, stepSpeed, shuffleDistance, forward, backward);
			farFoot.UpdateStepProgress(deltaTime, stepSpeed, shuffleDistance, forward, backward);
			nearFootBone.SetLocalPosition(thisTransform.InverseTransformPoint(nearFoot.worldPos));
			farFootBone.SetLocalPosition(thisTransform.InverseTransformPoint(farFoot.worldPos));
		}

		private void OnDrawGizmos()
		{
			if (Application.isPlaying)
			{
				Gizmos.color = Color.green;
				Gizmos.DrawSphere(nearFoot.worldPos, 0.15f);
				Gizmos.DrawWireSphere(nearFoot.worldPosNext, 0.15f);
				Gizmos.color = Color.magenta;
				Gizmos.DrawSphere(farFoot.worldPos, 0.15f);
				Gizmos.DrawWireSphere(farFoot.worldPosNext, 0.15f);
			}
		}
	}
}
