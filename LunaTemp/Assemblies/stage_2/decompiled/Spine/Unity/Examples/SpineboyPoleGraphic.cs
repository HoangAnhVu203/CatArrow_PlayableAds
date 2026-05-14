using System.Collections;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyPoleGraphic : MonoBehaviour
	{
		public SkeletonGraphic skeletonGraphic;

		[Space(18f)]
		public AnimationReferenceAsset run;

		public AnimationReferenceAsset pole;

		public float startX;

		public float endX;

		private const float Speed = 18f;

		private const float RunTimeScale = 1.5f;

		private IEnumerator Start()
		{
			AnimationState state = skeletonGraphic.AnimationState;
			while (true)
			{
				SetXPosition(startX);
				skeletonGraphic.enableSeparatorSlots = false;
				state.SetAnimation(0, run, true);
				state.TimeScale = 1.5f;
				while (base.transform.localPosition.x < endX)
				{
					base.transform.Translate(Vector3.right * 18f * Time.deltaTime);
					yield return null;
				}
				SetXPosition(endX);
				skeletonGraphic.enableSeparatorSlots = true;
				TrackEntry poleTrack = state.SetAnimation(0, pole, false);
				yield return new WaitForSpineAnimationComplete(poleTrack);
				yield return new WaitForSeconds(1f);
			}
		}

		private void SetXPosition(float x)
		{
			Vector3 tp = base.transform.localPosition;
			tp.x = x;
			base.transform.localPosition = tp;
		}
	}
}
