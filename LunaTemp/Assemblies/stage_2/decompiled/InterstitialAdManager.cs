using System;
using System.Collections;
using GoogleMobileAds.Api;
using UnityEngine;

public class InterstitialAdManager : MonoBehaviour
{
	public static InterstitialAdManager Instance;

	[SerializeField]
	private string adUnitId = "unused";

	private InterstitialAd _ad;

	private Action _onClosed;

	private int _retries = 0;

	private const int MAX_RETRIES = 3;

	private const float BASE_DELAY = 2f;

	private const float MAX_DELAY = 30f;

	private DateTime _lastShown = DateTime.MinValue;

	private readonly TimeSpan COOLDOWN = TimeSpan.FromSeconds(45.0);

	private const float RELOAD_AFTER_CLOSE = 45f;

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

	public void Show(Action onAdClosed, Action onNoAd)
	{
		if (DateTime.Now - _lastShown < COOLDOWN)
		{
			Debug.Log("[Interstitial] Cooldown → no ad");
			onNoAd?.Invoke();
		}
		else if (IsReady())
		{
			_onClosed = onAdClosed;
			_ad.Show();
		}
		else
		{
			Debug.Log("[Interstitial] Not ready");
			onNoAd?.Invoke();
			LoadAd();
		}
	}

	public void LoadAd()
	{
		if (_ad != null)
		{
			_ad.Destroy();
			_ad = null;
		}
		AdRequest request = new AdRequest();
		InterstitialAd.Load(adUnitId, request, delegate(InterstitialAd ad, LoadAdError error)
		{
			if (error != null || ad == null)
			{
				Debug.LogWarning("[Interstitial] Load failed: " + error);
				if (_retries < 3)
				{
					_retries++;
					float sec = Mathf.Min(30f, 2f * Mathf.Pow(2f, _retries - 1));
					StartCoroutine(LoadDelayed(sec));
				}
				else
				{
					Debug.LogWarning("[Interstitial] Retry limit reached.");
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
				Debug.Log("[Interstitial] Loaded.");
			}
		});
	}

	private void OnClosed()
	{
		_lastShown = DateTime.Now;
		_onClosed?.Invoke();
		_onClosed = null;
		_ad?.Destroy();
		_ad = null;
		StartCoroutine(LoadDelayed(45f));
	}

	private IEnumerator LoadDelayed(float sec)
	{
		yield return new WaitForSeconds(sec);
		LoadAd();
	}
}
