using UnityEngine;

namespace Spine.Unity.Examples
{
	public class RootMotionDeltaCompensation : MonoBehaviour
	{
		[SerializeField]
		protected SkeletonRootMotionBase rootMotion;

		public Transform targetPosition;

		public int trackIndex = 0;

		public bool adjustX = true;

		public bool adjustY = true;

		public float minScaleX = -999f;

		public float minScaleY = -999f;

		public float maxScaleX = 999f;

		public float maxScaleY = 999f;

		public bool allowXTranslation = false;

		public bool allowYTranslation = true;

		private void Start()
		{
			if (rootMotion == null)
			{
				rootMotion = GetComponent<SkeletonRootMotionBase>();
			}
		}

		private void Update()
		{
			AdjustDelta();
		}

		private void OnDisable()
		{
			if (adjustX)
			{
				rootMotion.rootMotionScaleX = 1f;
			}
			if (adjustY)
			{
				rootMotion.rootMotionScaleY = 1f;
			}
			if (allowXTranslation)
			{
				rootMotion.rootMotionTranslateXPerY = 0f;
			}
			if (allowYTranslation)
			{
				rootMotion.rootMotionTranslateYPerX = 0f;
			}
		}

		private void AdjustDelta()
		{
			Vector3 toTarget = targetPosition.position - base.transform.position;
			rootMotion.AdjustRootMotionToDistance(toTarget, trackIndex, adjustX, adjustY, minScaleX, maxScaleX, minScaleY, maxScaleY, allowXTranslation, allowYTranslation);
		}
	}
}
