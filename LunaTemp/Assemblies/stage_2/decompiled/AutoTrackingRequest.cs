using System.Collections;
using Unity.Advertisement.IosSupport.Components;
using UnityEngine;

public class AutoTrackingRequest : MonoBehaviour
{
	[SerializeField]
	private ContextScreenView contextScreenView;

	private void Start()
	{
		StartCoroutine(DelayRequestTracking());
	}

	private IEnumerator DelayRequestTracking()
	{
		yield return new WaitForSeconds(1.5f);
		if (contextScreenView != null)
		{
			contextScreenView.RequestAuthorizationTracking();
		}
		else
		{
			Debug.LogError("AutoTrackingRequest: ContextScreenView is not assigned.");
		}
	}
}
