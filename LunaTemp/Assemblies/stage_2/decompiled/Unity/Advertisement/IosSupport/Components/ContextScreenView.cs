using System;
using UnityEngine;

namespace Unity.Advertisement.IosSupport.Components
{
	public sealed class ContextScreenView : MonoBehaviour
	{
		public event Action sentTrackingAuthorizationRequest;

		public void RequestAuthorizationTracking()
		{
			Debug.LogWarning("Unity iOS Support: Tried to request iOS App Tracking Transparency native dialog, but the current platform is not iOS.");
		}
	}
}
