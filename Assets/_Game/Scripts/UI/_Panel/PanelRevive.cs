using UnityEngine;
using UnityEngine.UI;

public class PanelRevive : UICanvas
{
    private Button yesButton;
    private Button noButton;

    private void OnEnable()
    {
        CacheButtons();

        if (yesButton != null)
        {
            yesButton.onClick.RemoveListener(OnYesClick);
            yesButton.onClick.AddListener(OnYesClick);
        }

        if (noButton != null)
        {
            noButton.onClick.RemoveListener(OnNoClick);
            noButton.onClick.AddListener(OnNoClick);
        }
    }

    private void OnDisable()
    {
        if (yesButton != null)
            yesButton.onClick.RemoveListener(OnYesClick);

        if (noButton != null)
            noButton.onClick.RemoveListener(OnNoClick);
    }

    private void CacheButtons()
    {
        if (yesButton != null && noButton != null)
            return;

        Button firstFallback = null;
        Button secondFallback = null;

        foreach (var button in GetComponentsInChildren<Button>(true))
        {
            if (button == null)
                continue;

            firstFallback ??= button;
            if (button != firstFallback)
                secondFallback ??= button;

            var label = button.GetComponentInChildren<Text>(true);
            string text = label != null ? label.text.Trim().ToLowerInvariant() : string.Empty;

            if (text == "yes")
                yesButton = button;
            else if (text == "no")
                noButton = button;
        }

        yesButton ??= firstFallback;
        noButton ??= secondFallback;

        if (yesButton == null || noButton == null)
            Debug.LogError("[PanelRevive] Could not find both revive buttons.");
    }

    private void OnYesClick()
    {
        if (AudioManager.instance != null)
            AudioManager.Instance.PlayButton();

        GameManager.Instance?.AcceptRevive();
    }

    private void OnNoClick()
    {
        if (AudioManager.instance != null)
            AudioManager.Instance.PlayButton();

        GameManager.Instance?.DeclineRevive();
    }
}
