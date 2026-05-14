using System;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine;

public class RewardedAdManager : MonoBehaviour
{
	public static RewardedAdManager Instance;

	[SerializeField]
	private string adUnitId = "unused";

	private RewardedAd _ad;

	private Action _onEarned;

	private Action _onClosed;

	private int _retries = 0;

	private const int MAX_RETRIES = 3;

	private const float BASE_DELAY = 2f;

	private const float MAX_DELAY = 30f;

	private void Awake()
	{
		if (Instance == null)
		{
			Instance = this;
			UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
			LoadAd();
		}
		else
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	public bool IsReady()
	{
		return _ad != null && _ad.CanShowAd();
	}

	public void Show(Action onEarned, Action onClosed)
	{
		if (!IsReady())
		{
			Debug.Log("[Rewarded] Not ready");
			onClosed?.Invoke();
			LoadAd();
			return;
		}
		_onEarned = onEarned;
		_onClosed = onClosed;
		_ad.Show(delegate
		{
			_onEarned?.Invoke();
		});
	}

	public void LoadAd()
	{
		if (_ad != null)
		{
			_ad.Destroy();
			_ad = null;
		}
		RewardedAd.Load(adUnitId, new AdRequest(), delegate(RewardedAd ad, LoadAdError err)
		{
			if (err != null || ad == null)
			{
				Debug.LogWarning("[Rewarded] Load failed: " + err);
				if (_retries < 3)
				{
					_retries++;
					float sec = Mathf.Min(30f, 2f * Mathf.Pow(2f, _retries - 1));
					StartCoroutine(LoadDelayed(sec));
				}
				else
				{
					Debug.LogWarning("[Rewarded] Retry limit reached.");
				}
			}
			else
			{
				_ad = ad;
				_retries = 0;
				ad.OnAdFullScreenContentClosed += OnClosed;
				ad.OnAdFullScreenContentFailed += delegate
				{
					_onClosed?.Invoke();
					LoadAd();
				};
				Debug.Log("[Rewarded] Loaded.");
			}
		});
	}

	private void OnClosed()
	{
		_onClosed?.Invoke();
		_onClosed = null;
		_onEarned = null;
		_ad?.Destroy();
		_ad = null;
		StartCoroutine(LoadDelayed(0f));
	}

	private IEnumerator LoadDelayed(float sec)
	{
		yield return new WaitForSeconds(sec);
		LoadAd();
	}
}
