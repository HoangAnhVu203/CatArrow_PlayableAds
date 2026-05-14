using UnityEngine;

public class UICanvas : Singleton<UICanvas>
{
	[SerializeField]
	private bool isDestroyOnClose = false;

	private void Awake()
	{
		RectTransform rect = GetComponent<RectTransform>();
		float ratio = (float)Screen.width / (float)Screen.height;
		if (ratio > 2.1f)
		{
			Vector2 leftBottom = rect.offsetMin;
			Vector2 rightTop = rect.offsetMax;
			leftBottom.y = 0f;
			rightTop.y = -100f;
			rect.offsetMin = leftBottom;
			rect.offsetMax = rightTop;
		}
	}

	public virtual void SetUp()
	{
	}

	public virtual void Open()
	{
		base.gameObject.SetActive(true);
	}

	public virtual void Close(float time)
	{
		Invoke("CloseDirectly", time);
	}

	public virtual void CloseDirectly()
	{
		if (isDestroyOnClose)
		{
			Object.Destroy(base.gameObject);
		}
		else
		{
			base.gameObject.SetActive(false);
		}
	}
}
