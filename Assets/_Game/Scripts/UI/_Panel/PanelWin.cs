using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PanelWin : UICanvas
{
    [Header("Stars (size = 3)")]
    [SerializeField] private List<Image> stars;

    [Header("Optional Sprites")]
    [SerializeField] private Sprite starOn;
    [SerializeField] private Sprite starOff;

    [Header("Win Text")]
    [SerializeField] private Text winTxt;

    [Header("Scale Animation")]
    [SerializeField] private RectTransform panelRoot;
    [SerializeField] private float startScale = 0.7f;
    [SerializeField] private float endScale = 1f;
    [SerializeField] private float scaleDuration = 0.3f;

    string[] winMessages =
    {
        "Well Done",
        "Excellent",
        "Great Job",
        "Awesome",
        "Perfect",
        "Nice Move",
        "Fantastic"
    };

    private void OnEnable()
    {
        RefreshStars();
        RefreshWinText();
        PlayOpenAnimation();
    }

    private void OnDisable()
    {
        if (panelRoot == null)
            panelRoot = transform as RectTransform;

        if (panelRoot != null)
            panelRoot.DOKill();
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

    public void RefreshStars()
    {
        if (stars == null || stars.Count == 0) return;

        int heartLeft = 0;
        if (GameManager.Instance != null)
            heartLeft = Mathf.Clamp(GameManager.Instance.CurrentHeart, 0, stars.Count);

        if (starOn == null || starOff == null)
        {
            for (int i = 0; i < stars.Count; i++)
            {
                if (stars[i] == null) continue;
                stars[i].enabled = (i < heartLeft);
            }
        }
        else
        {
            for (int i = 0; i < stars.Count; i++)
            {
                if (stars[i] == null) continue;
                stars[i].enabled = true;
                stars[i].sprite = (i < heartLeft) ? starOn : starOff;
            }
        }

        Debug.Log($"[PanelWin] Hearts left = {heartLeft} => Stars = {heartLeft}");
    }

    public void NextLVBTN()
    {
        AdService.ShowInterstitial(
            onAdClosed: () =>
            {
                Debug.Log("Ad closed → resume after ad");
                GoToNextLevel();
            },
            onNoAd: () =>
            {
                Debug.Log("No ad → alternate flow");
                GoToNextLevel();
            }
        );
    }

    private void GoToNextLevel()
    {
        if (LevelManager.Instance != null)
            LevelManager.Instance.NextLevel();

        Destroy(gameObject);
    }

    private void RefreshWinText()
    {
        if (winTxt == null || winMessages == null || winMessages.Length == 0)
            return;

        int idx = Random.Range(0, winMessages.Length);
        winTxt.text = winMessages[idx];
    }
}