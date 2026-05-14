using System.Collections.Generic;
using Spine.Unity.AttachmentTools;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class CombinedSkin : MonoBehaviour
	{
		[SpineSkin("", "", true, false, false)]
		public List<string> skinsToCombine;

		private Skin combinedSkin;

		private void Start()
		{
			ISkeletonComponent skeletonComponent = GetComponent<ISkeletonComponent>();
			if (skeletonComponent == null)
			{
				return;
			}
			Skeleton skeleton = skeletonComponent.Skeleton;
			if (skeleton == null)
			{
				return;
			}
			combinedSkin = combinedSkin ?? new Skin("combined");
			combinedSkin.Clear();
			foreach (string skinName in skinsToCombine)
			{
				Skin skin = skeleton.Data.FindSkin(skinName);
				if (skin != null)
				{
					combinedSkin.AddAttachments(skin);
				}
			}
			skeleton.SetSkin(combinedSkin);
			skeleton.SetToSetupPose();
			if (skeletonComponent is IAnimationStateComponent animationStateComponent)
			{
				animationStateComponent.AnimationState.Apply(skeleton);
			}
		}
	}
}
