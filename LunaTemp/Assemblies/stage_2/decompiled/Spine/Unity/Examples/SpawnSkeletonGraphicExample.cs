using System.Collections;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpawnSkeletonGraphicExample : MonoBehaviour
	{
		public SkeletonDataAsset skeletonDataAsset;

		[SpineAnimation("", "skeletonDataAsset", true, false)]
		public string startingAnimation;

		[SpineSkin("", "skeletonDataAsset", true, false, false)]
		public string startingSkin = "base";

		public Material skeletonGraphicMaterial;

		private IEnumerator Start()
		{
			if (!(skeletonDataAsset == null))
			{
				skeletonDataAsset.GetSkeletonData(false);
				yield return new WaitForSeconds(1f);
				SkeletonGraphic sg = SkeletonGraphic.NewSkeletonGraphicGameObject(skeletonDataAsset, base.transform, skeletonGraphicMaterial);
				sg.gameObject.name = "SkeletonGraphic Instance";
				sg.Initialize(false);
				sg.Skeleton.SetSkin(startingSkin);
				sg.Skeleton.SetSlotsToSetupPose();
				sg.AnimationState.SetAnimation(0, startingAnimation, true);
			}
		}
	}
}
