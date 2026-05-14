using UnityEngine;

public class AdServiceRuntime : MonoBehaviour
{
	public static AdServiceRuntime Instance;

	private void Awake()
	{
		Instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
	}
}
