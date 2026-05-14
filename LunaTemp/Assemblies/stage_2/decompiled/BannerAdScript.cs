using System.Collections;
using UnityEngine;

public class BannerAdScript : MonoBehaviour
{
	[Header("AdMob Settings")]
	public string adUnitIdAndroid = "";

	public string adUnitIdIOS = "ca-app-pub-1650520002983936/3160864150";

	private void Start()
	{
	}

	private IEnumerator LoadBannerAfterDelay()
	{
		yield return new WaitForSeconds(4f);
		RequestBanner();
	}

	public void RequestBanner()
	{
	}
}
