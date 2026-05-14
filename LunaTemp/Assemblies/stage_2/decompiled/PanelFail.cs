using DG.Tweening;
using UnityEngine;

public class PanelFail : UICanvas
{
	[SerializeField]
	private RectTransform panelRoot;

	[SerializeField]
	private float startScale = 0.7f;

	[SerializeField]
	private float endScale = 1f;

	[SerializeField]
	private float scaleDuration = 0.3f;

	private void OnEnable()
	{
		PlayOpenAnimation();
	}

	public void RePlayBTN()
	{
		Singleton<LevelManager>.Instance.ReplayLevel();
		Object.Destroy(base.gameObject);
		Singleton<AudioManager>.Instance.PlayButton();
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
}
