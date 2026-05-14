using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace Spine.Unity.Examples
{
	public class SpineAnimationTesterTool : MonoBehaviour, IHasSkeletonDataAsset, IHasSkeletonComponent
	{
		[Serializable]
		public struct AnimationControl
		{
			[SpineAnimation("", "", true, false)]
			public string animationName;

			public bool loop;

			public KeyCode key;

			[Space]
			public bool useCustomMixDuration;

			public float mixDuration;
		}

		[Serializable]
		public class ControlledTrack
		{
			public List<AnimationControl> controls = new List<AnimationControl>();
		}

		public SkeletonAnimation skeletonAnimation;

		public bool useOverrideMixDuration;

		public float overrideMixDuration = 0.2f;

		public bool useOverrideAttachmentThreshold = true;

		[Range(0f, 1f)]
		public float attachmentThreshold = 0.5f;

		public bool useOverrideDrawOrderThreshold;

		[Range(0f, 1f)]
		public float drawOrderThreshold = 0.5f;

		[Space]
		public List<ControlledTrack> trackControls = new List<ControlledTrack>();

		[Header("UI")]
		public Text boundAnimationsText;

		public Text skeletonNameText;

		public SkeletonDataAsset SkeletonDataAsset => skeletonAnimation.SkeletonDataAsset;

		public ISkeletonComponent SkeletonComponent => skeletonAnimation;

		private void OnValidate()
		{
			if (skeletonNameText != null && skeletonAnimation != null && skeletonAnimation.skeletonDataAsset != null)
			{
				skeletonNameText.text = SkeletonDataAsset.name.Replace("_SkeletonData", "");
			}
			if (!(boundAnimationsText != null))
			{
				return;
			}
			StringBuilder boundAnimationsStringBuilder = new StringBuilder();
			boundAnimationsStringBuilder.AppendLine("Animation Controls:");
			for (int trackIndex = 0; trackIndex < trackControls.Count; trackIndex++)
			{
				if (trackIndex > 0)
				{
					boundAnimationsStringBuilder.AppendLine();
				}
				boundAnimationsStringBuilder.AppendFormat("---- Track {0} ---- \n", trackIndex);
				foreach (AnimationControl ba in trackControls[trackIndex].controls)
				{
					string animationName = ba.animationName;
					if (string.IsNullOrEmpty(animationName))
					{
						animationName = "SetEmptyAnimation";
					}
					boundAnimationsStringBuilder.AppendFormat("[{0}]  {1}\n", ba.key.ToString(), animationName);
				}
			}
			boundAnimationsText.text = boundAnimationsStringBuilder.ToString();
		}

		private void Start()
		{
			if (useOverrideMixDuration)
			{
				skeletonAnimation.AnimationState.Data.DefaultMix = overrideMixDuration;
			}
		}

		private void Update()
		{
			AnimationState animationState = skeletonAnimation.AnimationState;
			for (int trackIndex = 0; trackIndex < trackControls.Count; trackIndex++)
			{
				foreach (AnimationControl control in trackControls[trackIndex].controls)
				{
					if (!Input.GetKeyDown(control.key))
					{
						continue;
					}
					TrackEntry trackEntry;
					if (!string.IsNullOrEmpty(control.animationName))
					{
						trackEntry = animationState.SetAnimation(trackIndex, control.animationName, control.loop);
					}
					else
					{
						float mix = (control.useCustomMixDuration ? control.mixDuration : animationState.Data.DefaultMix);
						trackEntry = animationState.SetEmptyAnimation(trackIndex, mix);
					}
					if (trackEntry != null)
					{
						if (control.useCustomMixDuration)
						{
							trackEntry.MixDuration = control.mixDuration;
						}
						if (useOverrideAttachmentThreshold)
						{
							trackEntry.AttachmentThreshold = attachmentThreshold;
						}
						if (useOverrideDrawOrderThreshold)
						{
							trackEntry.DrawOrderThreshold = drawOrderThreshold;
						}
					}
					break;
				}
			}
		}
	}
}
