using UnityEngine;

namespace Spine.Unity.Examples
{
	public class SpineboyBeginnerView : MonoBehaviour
	{
		[Header("Components")]
		public SpineboyBeginnerModel model;

		public SkeletonAnimation skeletonAnimation;

		public AnimationReferenceAsset run;

		public AnimationReferenceAsset idle;

		public AnimationReferenceAsset aim;

		public AnimationReferenceAsset shoot;

		public AnimationReferenceAsset jump;

		public EventDataReferenceAsset footstepEvent;

		[Header("Audio")]
		public float footstepPitchOffset = 0.2f;

		public float gunsoundPitchOffset = 0.13f;

		public AudioSource footstepSource;

		public AudioSource gunSource;

		public AudioSource jumpSource;

		[Header("Effects")]
		public ParticleSystem gunParticles;

		private SpineBeginnerBodyState previousViewState;

		private void Start()
		{
			if (!(skeletonAnimation == null))
			{
				model.ShootEvent += PlayShoot;
				model.StartAimEvent += StartPlayingAim;
				model.StopAimEvent += StopPlayingAim;
				skeletonAnimation.AnimationState.Event += HandleEvent;
			}
		}

		private void HandleEvent(TrackEntry trackEntry, Event e)
		{
			if (e.Data == footstepEvent.EventData)
			{
				PlayFootstepSound();
			}
		}

		private void Update()
		{
			if (!(skeletonAnimation == null) && !(model == null))
			{
				if (skeletonAnimation.skeleton.ScaleX < 0f != model.facingLeft)
				{
					Turn(model.facingLeft);
				}
				SpineBeginnerBodyState currentModelState = model.state;
				if (previousViewState != currentModelState)
				{
					PlayNewStableAnimation();
				}
				previousViewState = currentModelState;
			}
		}

		private void PlayNewStableAnimation()
		{
			SpineBeginnerBodyState newModelState = model.state;
			if (previousViewState == SpineBeginnerBodyState.Jumping && newModelState != SpineBeginnerBodyState.Jumping)
			{
				PlayFootstepSound();
			}
			Animation nextAnimation;
			switch (newModelState)
			{
			case SpineBeginnerBodyState.Jumping:
				jumpSource.Play();
				nextAnimation = jump;
				break;
			case SpineBeginnerBodyState.Running:
				nextAnimation = run;
				break;
			default:
				nextAnimation = idle;
				break;
			}
			skeletonAnimation.AnimationState.SetAnimation(0, nextAnimation, true);
		}

		private void PlayFootstepSound()
		{
			footstepSource.Play();
			footstepSource.pitch = GetRandomPitch(footstepPitchOffset);
		}

		[ContextMenu("Check Tracks")]
		private void CheckTracks()
		{
			AnimationState state = skeletonAnimation.AnimationState;
			Debug.Log(state.GetCurrent(0));
			Debug.Log(state.GetCurrent(1));
		}

		public void PlayShoot()
		{
			TrackEntry shootTrack = skeletonAnimation.AnimationState.SetAnimation(1, shoot, false);
			shootTrack.AttachmentThreshold = 1f;
			shootTrack.MixDuration = 0f;
			TrackEntry empty1 = skeletonAnimation.state.AddEmptyAnimation(1, 0.5f, 0.1f);
			empty1.AttachmentThreshold = 1f;
			TrackEntry aimTrack = skeletonAnimation.AnimationState.SetAnimation(2, aim, false);
			aimTrack.AttachmentThreshold = 1f;
			aimTrack.MixDuration = 0f;
			TrackEntry empty2 = skeletonAnimation.state.AddEmptyAnimation(2, 0.5f, 0.1f);
			empty2.AttachmentThreshold = 1f;
			gunSource.pitch = GetRandomPitch(gunsoundPitchOffset);
			gunSource.Play();
			gunParticles.Play();
		}

		public void StartPlayingAim()
		{
			TrackEntry aimTrack = skeletonAnimation.AnimationState.SetAnimation(2, aim, true);
			aimTrack.AttachmentThreshold = 1f;
			aimTrack.MixDuration = 0f;
		}

		public void StopPlayingAim()
		{
			TrackEntry empty2 = skeletonAnimation.state.AddEmptyAnimation(2, 0.5f, 0.1f);
			empty2.AttachmentThreshold = 1f;
		}

		public void Turn(bool facingLeft)
		{
			skeletonAnimation.Skeleton.ScaleX = (facingLeft ? (-1f) : 1f);
		}

		public float GetRandomPitch(float maxPitchOffset)
		{
			return 1f + Random.Range(0f - maxPitchOffset, maxPitchOffset);
		}
	}
}
