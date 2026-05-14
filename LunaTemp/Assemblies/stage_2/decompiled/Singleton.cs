using UnityEngine;

public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
{
	public static T instance;

	public static T Instance
	{
		get
		{
			if ((Object)instance == (Object)null)
			{
				instance = Object.FindObjectOfType<T>();
				if ((Object)instance == (Object)null)
				{
					instance = new GameObject("T").AddComponent<T>();
				}
			}
			return instance;
		}
	}
}
