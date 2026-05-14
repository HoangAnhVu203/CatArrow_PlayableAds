using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Prototyping
{
	public class SpineEventUnityHandler : MonoBehaviour
	{
		[Serializable]
		public class EventPair
		{
			[SpineEvent("", "", true, false, false)]
			public string spineEvent;

			public UnityEvent unityHandler;

			public AnimationState.TrackEntryEventDelegate eventDelegate;
		}

		public List<EventPair> events = new List<EventPair>();

		private ISkeletonComponent skeletonComponent;

		private IAnimationStateComponent animationStateComponent;

		private void Start()
		{
			skeletonComponent = skeletonComponent ?? GetComponent<ISkeletonComponent>();
			if (skeletonComponent == null)
			{
				return;
			}
			animationStateComponent = animationStateComponent ?? (skeletonComponent as IAnimationStateComponent);
			if (animationStateComponent == null)
			{
				return;
			}
			Skeleton skeleton = skeletonComponent.Skeleton;
			if (skeleton == null)
			{
				return;
			}
			SkeletonData skeletonData = skeleton.Data;
			AnimationState state = animationStateComponent.AnimationState;
			foreach (EventPair ep in events)
			{
				EventData eventData = skeletonData.FindEvent(ep.spineEvent);
				ep.eventDelegate = ep.eventDelegate ?? ((AnimationState.TrackEntryEventDelegate)delegate(TrackEntry trackEntry, Event e)
				{
					if (e.Data == eventData)
					{
						ep.unityHandler.Invoke();
					}
				});
				state.Event += ep.eventDelegate;
			}
		}

		private void OnDestroy()
		{
			animationStateComponent = animationStateComponent ?? GetComponent<IAnimationStateComponent>();
			if (animationStateComponent == null)
			{
				return;
			}
			AnimationState state = animationStateComponent.AnimationState;
			foreach (EventPair ep in events)
			{
				if (ep.eventDelegate != null)
				{
					state.Event -= ep.eventDelegate;
				}
				ep.eventDelegate = null;
			}
		}
	}
}
