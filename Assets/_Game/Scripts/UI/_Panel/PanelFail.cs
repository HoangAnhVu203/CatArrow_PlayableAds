using UnityEngine;
using DG.Tweening;

public class PanelFail : UICanvas
{
    [SerializeField] private RectTransform panelRoot;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] private float scaleDuration = 0.3f;

    void OnEnable()
    {
        PlayOpenAnimation();
    }
    public void RePlayBTN()
    {
        LevelManager.Instance.ReplayLevel();
        Destroy(gameObject);
        AudioManager.Instance.PlayButton();
    }

    private void PlayOpenAnimation()
    {
        if (panelRoot == null)
            panelRoot = transform as RectTransform;

        if (panelRoot == null) return;

        panelRoot.DOKill();
        panelRoot.localScale = Vector3.one * startScale;
        panelRoot.DOScale(endScale, scaleDuration).SetEase(Ease.OutBack);
    }
}
