using System.Collections;
using UnityEngine;

[DisallowMultipleComponent]
public class NetworkManager : MonoBehaviour
{
	[Header("Network Check")]
	public float checkInterval = 2f;

	private bool isOfflinePanelShown = false;

	public static NetworkManager Instance { get; private set; }

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}

	private void Start()
	{
		StartCoroutine(CheckNetworkLoop());
	}

	private IEnumerator CheckNetworkLoop()
	{
		WaitForSecondsRealtime wait = new WaitForSecondsRealtime(checkInterval);
		while (true)
		{
			bool hasInternet = HasInternet();
			if (!hasInternet && !isOfflinePanelShown)
			{
				isOfflinePanelShown = true;
				Singleton<UIManager>.Instance.OpenUI<PanelMessage>();
				Singleton<GameManager>.Instance.EnterPause();
			}
			else if (hasInternet && isOfflinePanelShown)
			{
				isOfflinePanelShown = false;
				Singleton<UIManager>.Instance.CloseUIDirectly<PanelMessage>();
				Singleton<GameManager>.Instance.EnterResume();
			}
			yield return wait;
		}
	}

	private bool HasInternet()
	{
		return Application.internetReachability != NetworkReachability.NotReachable;
	}
}
