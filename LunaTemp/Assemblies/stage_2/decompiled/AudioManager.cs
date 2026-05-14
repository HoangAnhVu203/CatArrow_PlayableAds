using UnityEngine;

public class AudioManager : Singleton<AudioManager>
{
	[Header("Audio Sources")]
	public AudioSource musicSource;

	public AudioSource sfxSource;

	[Header("Clips")]
	public AudioClip bgmGameplay;

	public AudioClip sfxMergeBall;

	public AudioClip sfxWin;

	public AudioClip sfxLose;

	public AudioClip sfxButton;

	public AudioClip sfxClick;

	private void Awake()
	{
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Start()
	{
		PlayMusic(bgmGameplay);
	}

	public void PlaySFX(AudioClip clip)
	{
		if (!(clip == null) && IsSoundOn())
		{
			sfxSource.PlayOneShot(clip);
		}
	}

	public void PlayMusic(AudioClip clip)
	{
		if (!(clip == null) && IsMusicOn() && (!(musicSource.clip == clip) || !musicSource.isPlaying))
		{
			musicSource.clip = clip;
			musicSource.loop = true;
			musicSource.Play();
		}
	}

	public void PlaySoundClickLine()
	{
		PlaySFX(sfxClick);
	}

	public void PlayMergeBall()
	{
		PlaySFX(sfxMergeBall);
	}

	public void PlayWin()
	{
		PlaySFX(sfxWin);
	}

	public void PlayLose()
	{
		PlaySFX(sfxLose);
	}

	public void PlayButton()
	{
		PlaySFX(sfxButton);
	}

	public static bool IsSoundOn()
	{
		return PlayerPrefs.GetInt("SOUND_ON", 1) == 1;
	}

	public static bool IsMusicOn()
	{
		return PlayerPrefs.GetInt("MUSIC_ON", 1) == 1;
	}

	public static bool IsVibrationOn()
	{
		return PlayerPrefs.GetInt("VIBRATION_ON", 1) == 1;
	}
}
