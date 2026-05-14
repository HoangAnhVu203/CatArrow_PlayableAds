using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class PanelWin : UICanvas
{
	[Header("Stars (size = 3)")]
	[SerializeField]
	private List<Image> stars;

	[Header("Optional Sprites")]
	[SerializeField]
	private Sprite starOn;

	[SerializeField]
	private Sprite starOff;

	[Header("Win Text")]
	[SerializeField]
	private Text winTxt;

	[Header("Scale Animation")]
	[SerializeField]
	private RectTransform panelRoot;

	[SerializeField]
	private float startScale = 0.7f;

	[SerializeField]
	private float endScale = 1f;

	[SerializeField]
	private float scaleDuration = 0.3f;

	private string[] winMessages = new string[7] { "Well Done", "Excellent", "Great Job", "Awesome", "Perfect", "Nice Move", "Fantastic" };

	private void OnEnable()
	{
		RefreshStars();
		RefreshWinText();
		PlayOpenAnimation();
	}

	private void OnDisable()
	{
		if (panelRoot == null)
		{
			panelRoot = base.transform as RectTransform;
		}
		if (panelRoot != null)
		{
			panelRoot.DOKill();
		}
	}

	private void PlayOpenAnimation()
	{
		if (panelRoot == null)
		{
			panelRoot = base.transform as RectTransform;
		}
		if (!(panelRoot == null))
		{
			panelRoot.DOKill();
			panelRoot.localScale = Vector3.one * startScale;
			panelRoot.DOScale(endScale, scaleDuration).SetEase(Ease.OutBack);
		}
	}

	public void RefreshStars()
	{
		if (stars == null || stars.Count == 0)
		{
			return;
		}
		int heartLeft = 0;
		if (Singleton<GameManager>.Instance != null)
		{
			heartLeft = Mathf.Clamp(Singleton<GameManager>.Instance.CurrentHeart, 0, stars.Count);
		}
		if (starOn == null || starOff == null)
		{
			for (int j = 0; j < stars.Count; j++)
			{
				if (!(stars[j] == null))
				{
					stars[j].enabled = j < heartLeft;
				}
			}
		}
		else
		{
			for (int i = 0; i < stars.Count; i++)
			{
				if (!(stars[i] == null))
				{
					stars[i].enabled = true;
					stars[i].sprite = ((i < heartLeft) ? starOn : starOff);
				}
			}
		}
		Debug.Log($"[PanelWin] Hearts left = {heartLeft} => Stars = {heartLeft}");
	}

	public void NextLVBTN()
	{
		AdService.ShowInterstitial(delegate
		{
			Debug.Log("Ad closed → resume after ad");
			GoToNextLevel();
		}, delegate
		{
			Debug.Log("No ad → alternate flow");
			GoToNextLevel();
		});
	}

	private void GoToNextLevel()
	{
		if (Singleton<LevelManager>.Instance != null)
		{
			Singleton<LevelManager>.Instance.NextLevel();
		}
		Object.Destroy(base.gameObject);
	}

	private void RefreshWinText()
	{
		if (!(winTxt == null) && winMessages != null && winMessages.Length != 0)
		{
			int idx = Random.Range(0, winMessages.Length);
			winTxt.text = winMessages[idx];
		}
	}
}
