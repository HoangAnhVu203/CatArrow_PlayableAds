using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity
{
	public class SkeletonAnimationMulti : MonoBehaviour
	{
		private const int MainTrackIndex = 0;

		public bool initialFlipX;

		public bool initialFlipY;

		public string initialAnimation;

		public bool initialLoop;

		[Space]
		public List<SkeletonDataAsset> skeletonDataAssets = new List<SkeletonDataAsset>();

		[Header("Settings")]
		public MeshGenerator.Settings meshGeneratorSettings = MeshGenerator.Settings.Default;

		private readonly List<SkeletonAnimation> skeletonAnimations = new List<SkeletonAnimation>();

		private readonly Dictionary<string, Animation> animationNameTable = new Dictionary<string, Animation>();

		private readonly Dictionary<Animation, SkeletonAnimation> animationSkeletonTable = new Dictionary<Animation, SkeletonAnimation>();

		private SkeletonAnimation currentSkeletonAnimation;

		public Dictionary<Animation, SkeletonAnimation> AnimationSkeletonTable => animationSkeletonTable;

		public Dictionary<string, Animation> AnimationNameTable => animationNameTable;

		public SkeletonAnimation CurrentSkeletonAnimation => currentSkeletonAnimation;

		private void Clear()
		{
			foreach (SkeletonAnimation s in skeletonAnimations)
			{
				Object.Destroy(s.gameObject);
			}
			skeletonAnimations.Clear();
			animationNameTable.Clear();
			animationSkeletonTable.Clear();
		}

		private void SetActiveSkeleton(SkeletonAnimation skeletonAnimation)
		{
			foreach (SkeletonAnimation sa in skeletonAnimations)
			{
				sa.gameObject.SetActive(sa == skeletonAnimation);
			}
			currentSkeletonAnimation = skeletonAnimation;
		}

		private void Awake()
		{
			Initialize(false);
		}

		public void Initialize(bool overwrite)
		{
			if (skeletonAnimations.Count != 0 && !overwrite)
			{
				return;
			}
			Clear();
			MeshGenerator.Settings settings = meshGeneratorSettings;
			Transform thisTransform = base.transform;
			foreach (SkeletonDataAsset sda in skeletonDataAssets)
			{
				SkeletonAnimation sa = SkeletonAnimation.NewSkeletonAnimationGameObject(sda);
				sa.transform.SetParent(thisTransform, false);
				sa.SetMeshSettings(settings);
				sa.initialFlipX = initialFlipX;
				sa.initialFlipY = initialFlipY;
				Skeleton skeleton = sa.skeleton;
				skeleton.ScaleX = ((!initialFlipX) ? 1 : (-1));
				skeleton.ScaleY = ((!initialFlipY) ? 1 : (-1));
				sa.Initialize(false);
				skeletonAnimations.Add(sa);
			}
			Dictionary<string, Animation> animationNameTable = this.animationNameTable;
			Dictionary<Animation, SkeletonAnimation> animationSkeletonTable = this.animationSkeletonTable;
			foreach (SkeletonAnimation skeletonAnimation in skeletonAnimations)
			{
				foreach (Animation animationObject in skeletonAnimation.Skeleton.Data.Animations)
				{
					animationNameTable[animationObject.Name] = animationObject;
					animationSkeletonTable[animationObject] = skeletonAnimation;
				}
			}
			SetActiveSkeleton(skeletonAnimations[0]);
			SetAnimation(initialAnimation, initialLoop);
		}

		public Animation FindAnimation(string animationName)
		{
			animationNameTable.TryGetValue(animationName, out var animation);
			return animation;
		}

		public TrackEntry SetAnimation(string animationName, bool loop)
		{
			return SetAnimation(FindAnimation(animationName), loop);
		}

		public TrackEntry SetAnimation(Animation animation, bool loop)
		{
			if (animation == null)
			{
				return null;
			}
			animationSkeletonTable.TryGetValue(animation, out var skeletonAnimation);
			if (skeletonAnimation != null)
			{
				SetActiveSkeleton(skeletonAnimation);
				skeletonAnimation.skeleton.SetToSetupPose();
				TrackEntry trackEntry = skeletonAnimation.state.SetAnimation(0, animation, loop);
				skeletonAnimation.Update(0f);
				return trackEntry;
			}
			return null;
		}

		public void SetEmptyAnimation(float mixDuration)
		{
			currentSkeletonAnimation.state.SetEmptyAnimation(0, mixDuration);
		}

		public void ClearAnimation()
		{
			currentSkeletonAnimation.state.ClearTrack(0);
		}

		public TrackEntry GetCurrent()
		{
			return currentSkeletonAnimation.state.GetCurrent(0);
		}
	}
}
