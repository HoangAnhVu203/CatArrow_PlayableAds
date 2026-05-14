using Spine;
using Spine.Unity;
using UnityEngine;

public class SkeletonGraphicPlayAnimationAtEvent : MonoBehaviour
{
	public SkeletonGraphic skeletonGraphic;

	public int trackIndex = 0;

	public float playbackSpeed = 1f;

	public void PlayAnimationLooping(string animation)
	{
		TrackEntry entry = skeletonGraphic.AnimationState.SetAnimation(trackIndex, animation, true);
		entry.TimeScale = playbackSpeed;
	}

	public void PlayAnimationOnce(string animation)
	{
		TrackEntry entry = skeletonGraphic.AnimationState.SetAnimation(trackIndex, animation, false);
		entry.TimeScale = playbackSpeed;
	}

	public void ClearTrack()
	{
		skeletonGraphic.AnimationState.ClearTrack(trackIndex);
	}
}
