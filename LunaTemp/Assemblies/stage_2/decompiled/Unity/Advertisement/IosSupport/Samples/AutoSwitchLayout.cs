using UnityEngine;

namespace Unity.Advertisement.IosSupport.Samples
{
	[ExecuteInEditMode]
	public class AutoSwitchLayout : MonoBehaviour
	{
		public Transform portraitModeLayoutTransform;

		public Transform landscapeModeLayoutTransform;

		private float m_PreviousAspectRatio;

		private void Update()
		{
			float aspectRatio = 1f * (float)Screen.width / (float)Screen.height;
			if (!Mathf.Approximately(aspectRatio, m_PreviousAspectRatio) && (bool)portraitModeLayoutTransform && (bool)landscapeModeLayoutTransform)
			{
				m_PreviousAspectRatio = aspectRatio;
				if (aspectRatio > 1f)
				{
					landscapeModeLayoutTransform.gameObject.SetActive(true);
					portraitModeLayoutTransform.gameObject.SetActive(false);
				}
				else
				{
					portraitModeLayoutTransform.gameObject.SetActive(true);
					landscapeModeLayoutTransform.gameObject.SetActive(false);
				}
			}
		}
	}
}
