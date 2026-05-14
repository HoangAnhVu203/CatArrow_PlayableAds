using UnityEngine;
using UnityEngine.Events;

namespace Spine.Unity.Examples
{
	public class HeroEffectsHandlerExample : MonoBehaviour
	{
		public BasicPlatformerController eventSource;

		public UnityEvent OnJump;

		public UnityEvent OnLand;

		public UnityEvent OnHardLand;

		public void Awake()
		{
			if (!(eventSource == null))
			{
				eventSource.OnLand += OnLand.Invoke;
				eventSource.OnJump += OnJump.Invoke;
				eventSource.OnHardLand += OnHardLand.Invoke;
			}
		}
	}
}
