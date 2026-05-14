using UnityEngine;

public class HideForeverOnClick : MonoBehaviour
{
	[Header("Image + Button")]
	[SerializeField]
	private GameObject banner;

	[SerializeField]
	private GameObject button;

	private const string KEY = "HIDE_TUTORIAL_FOREVER";

	private void Start()
	{
		if (PlayerPrefs.GetInt("HIDE_TUTORIAL_FOREVER", 0) == 1)
		{
			Object.Destroy(banner);
			Object.Destroy(button);
		}
	}

	public void OnButtonClick()
	{
		PlayerPrefs.SetInt("HIDE_TUTORIAL_FOREVER", 1);
		PlayerPrefs.Save();
		Object.Destroy(banner);
		Object.Destroy(button);
	}
}
