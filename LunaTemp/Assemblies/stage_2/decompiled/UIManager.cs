using System;
using System.Collections.Generic;
using UnityEngine;

public class UIManager : Singleton<UIManager>
{
	private Dictionary<Type, UICanvas> canvasActives = new Dictionary<Type, UICanvas>();

	private Dictionary<Type, UICanvas> canvasPrefabs = new Dictionary<Type, UICanvas>();

	[SerializeField]
	private Transform parent;

	private void Awake()
	{
		UICanvas[] prefabs = Resources.LoadAll<UICanvas>("UI/");
		for (int i = 0; i < prefabs.Length; i++)
		{
			canvasPrefabs.Add(prefabs[i].GetType(), prefabs[i]);
		}
	}

	public T OpenUI<T>() where T : UICanvas
	{
		T canvas = GetUI<T>();
		canvas.SetUp();
		canvas.Open();
		return canvas;
	}

	public void CloseUI<T>(float time) where T : UICanvas
	{
		if (IsUILoaded<T>())
		{
			canvasActives[typeof(T)].Close(time);
		}
	}

	public UICanvas CloseUIDirectly<T>() where T : UICanvas
	{
		if (IsUILoaded<T>())
		{
			canvasActives[typeof(T)].CloseDirectly();
		}
		return null;
	}

	public bool IsUILoaded<T>() where T : UICanvas
	{
		return canvasActives.ContainsKey(typeof(T)) && canvasActives[typeof(T)] != null;
	}

	public bool IsUIOpened<T>() where T : UICanvas
	{
		return IsUILoaded<T>() && canvasActives[typeof(T)].gameObject.activeSelf;
	}

	public T GetUI<T>() where T : UICanvas
	{
		if (!IsUILoaded<T>())
		{
			T prefab = GetUIPrefabs<T>();
			T canvas = UnityEngine.Object.Instantiate(prefab, parent);
			canvasActives[typeof(T)] = canvas;
		}
		return canvasActives[typeof(T)] as T;
	}

	public T GetUIPrefabs<T>() where T : UICanvas
	{
		return canvasPrefabs[typeof(T)] as T;
	}

	public void CloseAll()
	{
		foreach (UICanvas canvas in canvasActives.Values)
		{
			if (canvas != null && canvas.gameObject.activeSelf)
			{
				canvas.Close(0f);
			}
		}
	}
}
