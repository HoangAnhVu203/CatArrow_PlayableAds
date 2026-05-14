using System.Collections;
using Unity.Advertisement.IosSupport.Components;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Unity.Advertisement.IosSupport.Samples
{
	public class ContextScreenManager : MonoBehaviour
	{
		public ContextScreenView contextScreenPrefab;

		private void Start()
		{
			Debug.Log("Unity iOS Support: App Tracking Transparency status not checked, because the platform is not iOS.");
			StartCoroutine(LoadNextScene());
		}

		private IEnumerator LoadNextScene()
		{
			SceneManager.LoadScene(1);
			yield return null;
		}
	}
}
