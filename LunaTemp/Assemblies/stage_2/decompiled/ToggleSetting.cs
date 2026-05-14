using UnityEngine;
using UnityEngine.UI;

public class ToggleSetting : MonoBehaviour
{
	public SettingType settingType;

	public Toggle toggle;

	public RectTransform checkmark;

	public Image background;

	public Vector2 leftPos = new Vector2(-30f, 0f);

	public Vector2 rightPos = new Vector2(200f, 0f);

	public Color onColor = Color.green;

	public Color offColor = Color.gray;

	private void Start()
	{
		toggle.onValueChanged.AddListener(OnToggleChanged);
		bool isOn = LoadState();
		toggle.isOn = isOn;
		ApplyVisual(isOn);
	}

	private bool LoadState()
	{
		switch (settingType)
		{
		case SettingType.Sound:
			return PlayerPrefs.GetInt("SOUND_ON", 1) == 1;
		case SettingType.Music:
			return PlayerPrefs.GetInt("MUSIC_ON", 1) == 1;
		case SettingType.Vibration:
			return PlayerPrefs.GetInt("VIBRATION_ON", 1) == 1;
		default:
			return true;
		}
	}

	private void SaveState(bool isOn)
	{
		switch (settingType)
		{
		case SettingType.Sound:
			PlayerPrefs.SetInt("SOUND_ON", isOn ? 1 : 0);
			break;
		case SettingType.Music:
			PlayerPrefs.SetInt("MUSIC_ON", isOn ? 1 : 0);
			if ((bool)Singleton<AudioManager>.Instance.musicSource)
			{
				Singleton<AudioManager>.Instance.musicSource.mute = !isOn;
			}
			break;
		case SettingType.Vibration:
			PlayerPrefs.SetInt("VIBRATION_ON", isOn ? 1 : 0);
			break;
		}
		PlayerPrefs.Save();
	}

	private void OnToggleChanged(bool isOn)
	{
		ApplyVisual(isOn);
		SaveState(isOn);
	}

	private void ApplyVisual(bool isOn)
	{
		checkmark.anchoredPosition = (isOn ? rightPos : leftPos);
		background.color = (isOn ? onColor : offColor);
	}
}
