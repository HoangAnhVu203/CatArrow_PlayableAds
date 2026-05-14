using System;

public static class AdService
{
	public static void ShowInterstitial(Action onAdClosed, Action onNoAd)
	{
		if (InterstitialAdManager.Instance == null)
		{
			onNoAd?.Invoke();
		}
		else
		{
			InterstitialAdManager.Instance.Show(onAdClosed, onNoAd);
		}
	}

	public static bool IsInterstitialReady()
	{
		return InterstitialAdManager.Instance != null && InterstitialAdManager.Instance.IsReady();
	}

	public static void ShowRewarded(Action onEarned, Action onClosed = null)
	{
		RewardedAdManager.Instance?.Show(onEarned, onClosed);
	}

	public static bool IsRewardedReady()
	{
		return RewardedAdManager.Instance != null && RewardedAdManager.Instance.IsReady();
	}
}
