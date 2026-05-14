using System;
using System.Collections.Generic;
using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SkeletonAnimationHandleExample : MonoBehaviour
	{
		[Serializable]
		public class StateNameToAnimationReference
		{
			public string stateName;

			public AnimationReferenceAsset animation;
		}

		[Serializable]
		public class AnimationTransition
		{
			public AnimationReferenceAsset from;

			public AnimationReferenceAsset to;

			public AnimationReferenceAsset transition;
		}

		public SkeletonAnimation skeletonAnimation;

		public List<StateNameToAnimationReference> statesAndAnimations = new List<StateNameToAnimationReference>();

		public List<AnimationTransition> transitions = new List<AnimationTransition>();

		public Animation TargetAnimation { get; private set; }

		private void Awake()
		{
			foreach (StateNameToAnimationReference entry2 in statesAndAnimations)
			{
				entry2.animation.Initialize();
			}
			foreach (AnimationTransition entry in transitions)
			{
				entry.from.Initialize();
				entry.to.Initialize();
				entry.transition.Initialize();
			}
		}

		public void SetFlip(float horizontal)
		{
			if (horizontal != 0f)
			{
				skeletonAnimation.Skeleton.ScaleX = ((horizontal > 0f) ? 1f : (-1f));
			}
		}

		public void PlayAnimationForState(string stateShortName, int layerIndex)
		{
			PlayAnimationForState(StringToHash(stateShortName), layerIndex);
		}

		public void PlayAnimationForState(int shortNameHash, int layerIndex)
		{
			Animation foundAnimation = GetAnimationForState(shortNameHash);
			if (foundAnimation != null)
			{
				PlayNewAnimation(foundAnimation, layerIndex);
			}
		}

		public Animation GetAnimationForState(string stateShortName)
		{
			return GetAnimationForState(StringToHash(stateShortName));
		}

		public Animation GetAnimationForState(int shortNameHash)
		{
			return statesAndAnimations.Find((StateNameToAnimationReference entry) => StringToHash(entry.stateName) == shortNameHash)?.animation;
		}

		public void PlayNewAnimation(Animation target, int layerIndex)
		{
			Animation transition = null;
			Animation current = null;
			current = GetCurrentAnimation(layerIndex);
			if (current != null)
			{
				transition = TryGetTransition(current, target);
			}
			if (transition != null)
			{
				skeletonAnimation.AnimationState.SetAnimation(layerIndex, transition, false);
				skeletonAnimation.AnimationState.AddAnimation(layerIndex, target, true, 0f);
			}
			else
			{
				skeletonAnimation.AnimationState.SetAnimation(layerIndex, target, true);
			}
			TargetAnimation = target;
		}

		public void PlayOneShot(Animation oneShot, int layerIndex)
		{
			AnimationState state = skeletonAnimation.AnimationState;
			state.SetAnimation(0, oneShot, false);
			Animation transition = TryGetTransition(oneShot, TargetAnimation);
			if (transition != null)
			{
				state.AddAnimation(0, transition, false, 0f);
			}
			state.AddAnimation(0, TargetAnimation, true, 0f);
		}

		private Animation TryGetTransition(Animation from, Animation to)
		{
			foreach (AnimationTransition transition in transitions)
			{
				if (transition.from.Animation == from && transition.to.Animation == to)
				{
					return transition.transition.Animation;
				}
			}
			return null;
		}

		private Animation GetCurrentAnimation(int layerIndex)
		{
			return skeletonAnimation.AnimationState.GetCurrent(layerIndex)?.Animation;
		}

		private int StringToHash(string s)
		{
			return Animator.StringToHash(s);
		}
	}
}
