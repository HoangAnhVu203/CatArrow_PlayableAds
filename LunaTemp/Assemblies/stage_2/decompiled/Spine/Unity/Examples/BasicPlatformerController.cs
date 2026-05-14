using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Examples
{
	[RequireComponent(typeof(CharacterController))]
	public class BasicPlatformerController : MonoBehaviour
	{
		public enum CharacterState
		{
			None,
			Idle,
			Walk,
			Run,
			Crouch,
			Rise,
			Fall,
			Attack
		}

		[Header("Components")]
		public CharacterController controller;

		[Header("Controls")]
		public string XAxis = "Horizontal";

		public string YAxis = "Vertical";

		public string JumpButton = "Jump";

		[Header("Moving")]
		public float walkSpeed = 1.5f;

		public float runSpeed = 7f;

		public float gravityScale = 6.6f;

		[Header("Jumping")]
		public float jumpSpeed = 25f;

		public float minimumJumpDuration = 0.5f;

		public float jumpInterruptFactor = 0.5f;

		public float forceCrouchVelocity = 25f;

		public float forceCrouchDuration = 0.5f;

		[Header("Animation")]
		public SkeletonAnimationHandleExample animationHandle;

		private Vector2 input = default(Vector2);

		private Vector3 velocity = default(Vector3);

		private float minimumJumpEndTime = 0f;

		private float forceCrouchEndTime;

		private bool wasGrounded = false;

		private CharacterState previousState;

		private CharacterState currentState;

		public event UnityAction OnJump;

		public event UnityAction OnLand;

		public event UnityAction OnHardLand;

		private void Update()
		{
			float dt = Time.deltaTime;
			bool isGrounded = controller.isGrounded;
			bool landed = !wasGrounded && isGrounded;
			input.x = Input.GetAxis(XAxis);
			input.y = Input.GetAxis(YAxis);
			bool inputJumpStop = Input.GetButtonUp(JumpButton);
			bool inputJumpStart = Input.GetButtonDown(JumpButton);
			bool doCrouch = (isGrounded && input.y < -0.5f) || forceCrouchEndTime > Time.time;
			bool doJumpInterrupt = false;
			bool doJump = false;
			bool hardLand = false;
			if (landed && 0f - velocity.y > forceCrouchVelocity)
			{
				hardLand = true;
				doCrouch = true;
				forceCrouchEndTime = Time.time + forceCrouchDuration;
			}
			if (!doCrouch)
			{
				if (isGrounded)
				{
					if (inputJumpStart)
					{
						doJump = true;
					}
				}
				else
				{
					doJumpInterrupt = inputJumpStop && Time.time < minimumJumpEndTime;
				}
			}
			Vector3 gravityDeltaVelocity = Physics.gravity * gravityScale * dt;
			if (doJump)
			{
				velocity.y = jumpSpeed;
				minimumJumpEndTime = Time.time + minimumJumpDuration;
			}
			else if (doJumpInterrupt && velocity.y > 0f)
			{
				velocity.y *= jumpInterruptFactor;
			}
			velocity.x = 0f;
			if (!doCrouch && input.x != 0f)
			{
				velocity.x = ((Mathf.Abs(input.x) > 0.6f) ? runSpeed : walkSpeed);
				velocity.x *= Mathf.Sign(input.x);
			}
			if (!isGrounded)
			{
				if (wasGrounded)
				{
					if (velocity.y < 0f)
					{
						velocity.y = 0f;
					}
				}
				else
				{
					velocity += gravityDeltaVelocity;
				}
			}
			controller.Move(velocity * dt);
			wasGrounded = isGrounded;
			if (isGrounded)
			{
				if (doCrouch)
				{
					currentState = CharacterState.Crouch;
				}
				else if (input.x == 0f)
				{
					currentState = CharacterState.Idle;
				}
				else
				{
					currentState = ((Mathf.Abs(input.x) > 0.6f) ? CharacterState.Run : CharacterState.Walk);
				}
			}
			else
			{
				currentState = ((velocity.y > 0f) ? CharacterState.Rise : CharacterState.Fall);
			}
			bool stateChanged = previousState != currentState;
			previousState = currentState;
			if (stateChanged)
			{
				HandleStateChanged();
			}
			if (input.x != 0f)
			{
				animationHandle.SetFlip(input.x);
			}
			if (doJump)
			{
				this.OnJump();
			}
			if (landed)
			{
				if (hardLand)
				{
					this.OnHardLand();
				}
				else
				{
					this.OnLand();
				}
			}
		}

		private void HandleStateChanged()
		{
			string stateName = null;
			switch (currentState)
			{
			case CharacterState.Idle:
				stateName = "idle";
				break;
			case CharacterState.Walk:
				stateName = "walk";
				break;
			case CharacterState.Run:
				stateName = "run";
				break;
			case CharacterState.Crouch:
				stateName = "crouch";
				break;
			case CharacterState.Rise:
				stateName = "rise";
				break;
			case CharacterState.Fall:
				stateName = "fall";
				break;
			case CharacterState.Attack:
				stateName = "attack";
				break;
			}
			animationHandle.PlayAnimationForState(stateName, 0);
		}
	}
}
