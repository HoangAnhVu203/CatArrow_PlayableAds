using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

enum PostFreeHintStep
{
    Idle = 0,        
    Armed = 1,       
}
enum PostFreeEraseStep
{
    Idle = 0,
    Armed = 1,
}
public class PanelGamePlay : UICanvas
{
    const string PREF_FREE_HINT_COUNT = "FREE_HINT_COUNT";
    const string PREF_POST_FREE_HINT_STEP = "POST_FREE_HINT_STEP";
    const int DEFAULT_FREE_HINT_COUNT = 3;

    const string PREF_FREE_ERASE_COUNT = "FREE_ERASE_COUNT";
    const string PREF_POST_FREE_ERASE_STEP = "POST_FREE_ERASE_STEP";
    const string PREF_ERASE_TUTORIAL_DONE = "ERASE_TUTORIAL_DONE";
    const int DEFAULT_FREE_ERASE_COUNT = 1;

    [Header("UI - Level")]
    [SerializeField] private Text levelText;

    [Header("UI - Heart")]       
    [SerializeField] private List<Image> heartIcons;

    [Header("UI - Hint")]
    [SerializeField] private Sprite hintDepletedSprite;

    List<LineRenderer> previewLines = new List<LineRenderer>();
    GridWavyLineMesh hintedLine;
    GridWavyLineMesh hintLockedLine;
    Coroutine hintUnlockCR;
    LineRenderer hintPathLR;
    Button hintButton;
    Image hintButtonIcon;
    Image hintCountBadgeImage;
    Text hintCountTextLegacy;
    TMP_Text hintCountTextTMP;
    Sprite hintDefaultSprite;

    [Header("UI - Erase")]
    [SerializeField] private Sprite eraseDepletedSprite;
    [SerializeField] private GameObject eraseTutorialHandPrefab;

    Button eraseButton;
    Image eraseButtonIcon;
    Image eraseCountBadgeImage;
    Text eraseCountTextLegacy;
    TMP_Text eraseCountTextTMP;
    Sprite eraseDefaultSprite;
    GameObject eraseTutorialHandInstance;
    Transform eraseTutorialTextRoot;
    Coroutine cameraMoveCR;

    [Header("Camera Focus")]
    [SerializeField] private float cameraFocusDuration = 0.35f;
    [SerializeField] private AnimationCurve cameraFocusEase = null;

    void OnEnable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHeartChanged += HandleHeartChanged;
            GameManager.Instance.OnShowPathChanged += HandleShowPathChanged;
            GameManager.Instance.OnHintChanged += HandleHintChanged;
            GameManager.Instance.OnHintTargetConsumed += HandleHintTargetConsumed;
            GameManager.Instance.OnEraseChanged += HandleEraseChanged;
            GameManager.Instance.OnEraseConsumed += HandleEraseConsumed;
        }
            

        if (LevelManager.Instance != null)
            LevelManager.Instance.OnLevelLoaded += HandleLevelLoaded;

        RefreshAll();
    }

    void OnDisable()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnHeartChanged -= HandleHeartChanged;
            GameManager.Instance.OnShowPathChanged -= HandleShowPathChanged;
            GameManager.Instance.OnHintChanged -= HandleHintChanged;
            GameManager.Instance.OnHintTargetConsumed -= HandleHintTargetConsumed;
            GameManager.Instance.OnEraseChanged -= HandleEraseChanged;
            GameManager.Instance.OnEraseConsumed -= HandleEraseConsumed;
        }
            

        if (LevelManager.Instance != null)
            LevelManager.Instance.OnLevelLoaded -= HandleLevelLoaded;

        StopHintTracking();
        StopCameraFocus();
        HideEraseTutorialHand();
        SetEraseTutorialTextVisible(false);
        ClearHintVisual();
    }

    private void RefreshAll()
    {
        if (GameManager.Instance != null)
            HandleHeartChanged(GameManager.Instance.CurrentHeart, GameManager.Instance.MaxHeart);

        if (LevelManager.Instance != null)
            HandleLevelLoaded(LevelManager.Instance.CurrentLevelNumber, LevelManager.Instance.TotalLevels);

        RefreshHintUI();
        RefreshEraseUI();
    }

    private void HandleHeartChanged(int current, int max)
    {
        if (heartIcons != null && heartIcons.Count > 0)
        {
            for (int i = 0; i < heartIcons.Count; i++)
            {
                if (heartIcons[i] == null) continue;
                heartIcons[i].enabled = (i < current);
            }
        }
    }

    private void HandleLevelLoaded(int levelNumber, int total)
    {
        if (levelText == null) return;
        levelText.text = $"Level {levelNumber}";
    }

    //=== Button ===

    public void RePlayBTN()
    {
        LevelManager.Instance.ReplayLevel();
        AudioManager.Instance.PlayButton();

        AdService.ShowInterstitial(
    onAdClosed: () =>
    {
        Debug.Log("Ad closed → resume after ad");
    },
    onNoAd: () =>
    {
        Debug.Log("No ad → alternate flow");
    }
);
        
    }

    public void OpenSetiingUI()
    {
        UIManager.Instance.OpenUI<PanelSetting>();
        AudioManager.Instance.PlayButton();
    }

    public void OnEraseButtonClick()    
    {
        if (!CanClickEraseButton())
            return;

        AudioManager.Instance.PlayButton();

        if (GameManager.Instance == null)
            return;

        int freeCount = GetFreeEraseCount();

        // ===== GIAI ĐOẠN CÒN FREE =====
        if (freeCount > 0)
        {
            if (TryConsumeFreeErase())
            {
                GameManager.Instance.SetEraseMode(true);
            }

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
            return;
        }

        // ===== GIAI ĐOẠN HẾT FREE =====
        var step = GetPostFreeEraseStep();

        // Click 1: cộng thêm 1 lượt erase để dùng ở click sau
        if (step == PostFreeEraseStep.Idle)
        {
            GrantPostFreeEraseCharge();

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
            return;
        }

        // Click 2: dùng lượt đã có để bật erase
        if (step == PostFreeEraseStep.Armed)
        {
            SetPostFreeEraseStep(PostFreeEraseStep.Idle);
            GameManager.Instance.SetEraseMode(true);

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
        }
    }

    public void OnShowPathButtonClick()
    {
        bool next = !GameManager.Instance.ShowPathMode;
        GameManager.Instance.SetShowPathMode(next);
        AudioManager.Instance.PlayButton();

        StartCoroutine(ScaleButton(
            UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                .transform as RectTransform
        ));
    }

    public void OnHintButtonClick()
    {
        if (!CanClickHintButton())
            return;

        AudioManager.Instance.PlayButton();

        if (GameManager.Instance == null)
            return;

        int freeCount = GetFreeHintCount();

        // ===== GIAI ĐOẠN CÒN FREE =====
        if (freeCount > 0)
        {
            if (FindHintCandidate() != null && TryConsumeFreeHint())
            {
                ActivateHint();
            }

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
            return;
        }

        // ===== GIAI ĐOẠN HẾT FREE =====
        var step = GetPostFreeHintStep();

        // Click 1: cộng thêm 1 lượt hint để dùng ở click sau
        if (step == PostFreeHintStep.Idle)
        {
            GrantPostFreeHintCharge();

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
            return;
        }

        // Click 2: dùng lượt đã có để hiện hint
        if (step == PostFreeHintStep.Armed && FindHintCandidate() != null)
        {
            SetPostFreeHintStep(PostFreeHintStep.Idle);
            ActivateHint();

            StartCoroutine(ScaleButton(
                UnityEngine.EventSystems.EventSystem.current.currentSelectedGameObject
                    .transform as RectTransform
            ));
        }
    }

    //===Helper===
    IEnumerator ScaleButton(RectTransform rt)
    {
        if (rt == null) yield break;

        Vector3 normal = Vector3.one;
        Vector3 big = Vector3.one * 1.08f;

        float t = 0f;

        // scale up
        while (t < 0.08f)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(normal, big, t / 0.08f);
            yield return null;
        }

        t = 0f;

        // scale down
        while (t < 0.08f)
        {
            t += Time.unscaledDeltaTime;
            rt.localScale = Vector3.Lerp(big, normal, t / 0.08f);
            yield return null;
        }

        rt.localScale = normal;
    }

    void BuildPreviewPaths()
    {
        ClearPreviewPaths();

        var lines = FindObjectsOfType<GridWavyLineMesh>();
        if (lines == null || lines.Length == 0) return;

        float cellWorldSize = FindObjectOfType<GridManager>().cellSize; 

        var mat = new Material(Shader.Find("Sprites/Default"));
        Color gray = new Color(0.9f, 0.9f, 0.9f, 0.8f);

        foreach (var l in lines)
        {
            if (l == null) continue;
            if (!l.TryGetPreviewPathWorld(out var ptsW) || ptsW == null || ptsW.Length < 2) continue;

            // ✅ luôn nối thêm 20 ô, không phụ thuộc extraOutCells
            ptsW = BuildFixedOutPath(ptsW, cellWorldSize, outCells: 20, stepPerCell: 1);

            Transform parent = l.transform;

            GameObject go = new GameObject("PathPreview");
            go.transform.SetParent(parent, false);

            var lr = go.AddComponent<LineRenderer>();
            lr.material = mat;
            lr.useWorldSpace = false;

            // WORLD -> LOCAL (copy mảng mới, không phá ptsW)
            var local = new Vector3[ptsW.Length];
            for (int i = 0; i < ptsW.Length; i++)
                local[i] = parent.InverseTransformPoint(ptsW[i]);

            lr.positionCount = local.Length;
            lr.SetPositions(local);

            lr.startWidth = 0.08f;
            lr.endWidth = 0.08f;
            lr.numCapVertices = 4;
            lr.numCornerVertices = 4;
            lr.sortingOrder = -1;
            lr.startColor = gray;
            lr.endColor = gray;

            previewLines.Add(lr);
        }
    }




    void ClearPreviewPaths()
    {
        foreach (var lr in previewLines)
            if (lr) Destroy(lr.gameObject);

        previewLines.Clear();
    }

    void HandleShowPathChanged(bool on)
    {
        Debug.Log("ShowPathChanged: " + on);
        if (on) BuildPreviewPaths();
        else ClearPreviewPaths();
    }

    int GetFreeHintCount()
    {
        return Mathf.Max(0, PlayerPrefs.GetInt(PREF_FREE_HINT_COUNT, DEFAULT_FREE_HINT_COUNT));
    }

    bool TryConsumeFreeHint()
    {
        int count = GetFreeHintCount();
        if (count <= 0)
        {
            RefreshHintUI();
            return false;
        }

        PlayerPrefs.SetInt(PREF_FREE_HINT_COUNT, count - 1);
        PlayerPrefs.Save();
        RefreshHintUI();
        return true;
    }

    void RefreshHintUI()
    {
        CacheHintUIRefs();

        int freeCount = GetFreeHintCount();
        bool hasFreeHint = freeCount > 0;
        PostFreeHintStep step = GetPostFreeHintStep();

        bool showBadge = false;
        string badgeText = "";

        if (hasFreeHint)
        {
            showBadge = true;
            badgeText = freeCount.ToString();
        }
        else if (step == PostFreeHintStep.Armed)
        {
            showBadge = true;
            badgeText = "1";
        }

        if (hintButton != null)
            hintButton.interactable = CanClickHintButton();

        if (hintButtonIcon != null)
        {
            if (hintDefaultSprite == null)
                hintDefaultSprite = hintButtonIcon.sprite;

            hintButtonIcon.sprite = hintDefaultSprite;
        }

        if (hintCountBadgeImage != null)
            hintCountBadgeImage.gameObject.SetActive(showBadge);

        if (hintCountTextLegacy != null)
        {
            hintCountTextLegacy.text = badgeText;
            hintCountTextLegacy.gameObject.SetActive(showBadge);
        }

        if (hintCountTextTMP != null)
        {
            hintCountTextTMP.text = badgeText;
            hintCountTextTMP.gameObject.SetActive(showBadge);
        }
    }

    void CacheHintUIRefs()
    {
        if (hintButtonIcon != null)
            return;

        Transform hintRoot = FindChildRecursive(transform, "Hint - Item (1)");
        if (hintRoot == null)
            return;

        hintButton = hintRoot.GetComponent<Button>();
        hintButtonIcon = hintRoot.GetComponent<Image>();
        if (hintButtonIcon != null && hintDefaultSprite == null)
            hintDefaultSprite = hintButtonIcon.sprite;

        Transform badgeRoot = FindChildRecursive(hintRoot, "Image");
        if (badgeRoot != null)
        {
            hintCountBadgeImage = badgeRoot.GetComponent<Image>();
            hintCountTextLegacy = badgeRoot.GetComponentInChildren<Text>(true);
            hintCountTextTMP = badgeRoot.GetComponentInChildren<TMP_Text>(true);
        }
    }

    Transform FindChildRecursive(Transform root, string childName)
    {
        if (root == null) return null;
        if (root.name == childName) return root;

        for (int i = 0; i < root.childCount; i++)
        {
            Transform found = FindChildRecursive(root.GetChild(i), childName);
            if (found != null)
                return found;
        }

        return null;
    }

    void HandleHintChanged(bool on)
    {
        if (on)
        {
            if (GameManager.Instance != null && GameManager.Instance.ShowPathMode)
                GameManager.Instance.SetShowPathMode(false);

            PickAndShowHint();
        }
        else
        {
            ClearHintVisual();
        }

        RefreshHintUI();
        RefreshEraseUI();
    }

    void HandleEraseChanged(bool on)
    {
        if (on)
        {
            TryShowEraseTutorial();
        }
        else
        {
            HideEraseTutorialHand();
        }

        RefreshEraseUI();
        RefreshHintUI();
    }

    void PickAndShowHint()
    {
        GridWavyLineMesh pick = FindHintCandidate();

        if (pick == hintedLine)
        {
            FocusCameraOnHintedLine(pick);
            return;
        }

        ClearHintVisual();

        if (!pick)
        {
            if (GameManager.Instance != null && GameManager.Instance.HintMode)
                GameManager.Instance.SetHintMode(false);
            return;
        }

        hintedLine = pick;
        hintedLine.SetHintHighlight(true);
        ShowHintPath(hintedLine);
        FocusCameraOnHintedLine(hintedLine);
    }

    void ShowHintPath(GridWavyLineMesh line)
    {
        if (line == null) return;
        if (!line.TryGetPreviewPathWorld(out var ptsW) || ptsW == null || ptsW.Length < 2) return;

        float cellWorldSize = FindObjectOfType<GridManager>().cellSize; 
        ptsW = BuildFixedOutPath(ptsW, cellWorldSize, outCells: 20, stepPerCell: 1);

        Transform parent = line.transform;

        if (hintPathLR == null)
        {
            var go = new GameObject("HintPath");
            go.transform.SetParent(parent, false);

            hintPathLR = go.AddComponent<LineRenderer>();
            hintPathLR.useWorldSpace = false;
            hintPathLR.material = new Material(Shader.Find("Sprites/Default"));
            hintPathLR.numCapVertices = 4;
            hintPathLR.numCornerVertices = 4;
            hintPathLR.startWidth = 0.08f;
            hintPathLR.endWidth = 0.08f;
            hintPathLR.sortingOrder = -1;
            hintPathLR.startColor = Color.green;
            hintPathLR.endColor = Color.green;
        }
        else if (hintPathLR.transform.parent != parent)
        {
            hintPathLR.transform.SetParent(parent, false);
        }

        // WORLD -> LOCAL (copy)
        var local = new Vector3[ptsW.Length];
        for (int i = 0; i < ptsW.Length; i++)
            local[i] = parent.InverseTransformPoint(ptsW[i]);

        hintPathLR.positionCount = local.Length;
        hintPathLR.SetPositions(local);
    }




    void ClearHintVisual()
    {
        if (hintedLine != null) hintedLine.SetHintHighlight(false);
        hintedLine = null;

        if (hintPathLR != null)
        {
            Destroy(hintPathLR.gameObject);
            hintPathLR = null;
        }
    }

    public void OnBackClick()
    {
        AudioManager.Instance.PlayButton();
        AdService.ShowInterstitial(
    onAdClosed: () =>
    {
        Debug.Log("Ad closed → resume after ad");
    },
    onNoAd: () =>
    {
        Debug.Log("No ad → alternate flow");
    }
);
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance.HintMode) GameManager.Instance.SetHintMode(false);
            if (GameManager.Instance.ShowPathMode) GameManager.Instance.SetShowPathMode(false);
            GameManager.Instance.SetEraseMode(false);

            // SetPostFreeHintStep(PostFreeHintStep.Idle);
            // SetPostFreeEraseStep(PostFreeEraseStep.Idle);
        }

        StopHintTracking();
        StopCameraFocus();
        HideEraseTutorialHand();
        ClearHintVisual();
        ClearPreviewPaths();

        UIManager.Instance.CloseUIDirectly<PanelGamePlay>();

        UIManager.Instance.OpenUI<FooterTabBar>();

        if (LevelManager.Instance != null && LevelManager.Instance.CurrentMode == LevelManager.LevelMode.Daily)
        {
            UIManager.Instance.OpenUI<PanelCalendar>();
            UIManager.Instance.CloseUIDirectly<PanelHome>();

        }
        else
        {
            UIManager.Instance.OpenUI<PanelHome>();
            UIManager.Instance.CloseUIDirectly<PanelCalendar>();
        }
    }

    // luôn nối thêm đúng outCells (20) theo hướng đoạn cuối
    Vector3[] BuildFixedOutPath(Vector3[] ptsW, float cellWorldSize, int outCells = 20, int stepPerCell = 1)
    {
        if (ptsW == null || ptsW.Length < 2) return ptsW;

        // hướng đi ra: lấy từ 2 điểm cuối
        Vector3 last = ptsW[ptsW.Length - 1];
        Vector3 prev = ptsW[ptsW.Length - 2];

        Vector3 dir = (last - prev);
        if (dir.sqrMagnitude < 0.000001f) return ptsW;
        dir.Normalize();

        // số điểm thêm vào (càng nhiều càng mượt)
        int steps = Mathf.Max(1, outCells * Mathf.Max(1, stepPerCell));
        float stepDist = (cellWorldSize * outCells) / steps;

        var list = new List<Vector3>(ptsW.Length + steps);
        list.AddRange(ptsW);

        for (int i = 1; i <= steps; i++)
            list.Add(last + dir * (stepDist * i));

        return list.ToArray();
    }

    public void NextLVBtn()
    {
        LevelManager.Instance.NextLevel();
        AudioManager.Instance.PlayButton();
    }

    PostFreeHintStep GetPostFreeHintStep()
    {
        return (PostFreeHintStep)PlayerPrefs.GetInt(PREF_POST_FREE_HINT_STEP, 0);
    }

    void SetPostFreeHintStep(PostFreeHintStep step)
    {
        PlayerPrefs.SetInt(PREF_POST_FREE_HINT_STEP, (int)step);
        PlayerPrefs.Save();
        RefreshHintUI();
    }

    GridWavyLineMesh FindHintCandidate()
    {
        var lines = FindObjectsOfType<GridWavyLineMesh>();

        foreach (var l in lines)
        {
            if (!l || !l.gameObject.activeInHierarchy) continue;
            if (l.CanExitWithoutBlock_ForHint())
                return l;
        }

        return null;
    }

    void ActivateHint()
    {
        if (GameManager.Instance == null)
            return;

        if (FindHintCandidate() == null)
        {
            RefreshHintUI();
            return;
        }

        GameManager.Instance.SetHintMode(true);
    }

    void GrantPostFreeHintCharge()
    {
        if (AdService.IsRewardedReady())
        {
            AdService.ShowRewarded(
                onEarned: () =>
                {
                    if (!this) return;
                    SetPostFreeHintStep(PostFreeHintStep.Armed);
                },
                onClosed: RefreshHintUI
            );
            return;
        }

        SetPostFreeHintStep(PostFreeHintStep.Armed);
    }

    bool CanClickHintButton()
    {
        if (GameManager.Instance == null)
            return false;

        if (GameManager.Instance.EraseMode)
            return false;

        if (GameManager.Instance.HintMode)
            return false;

        if (hintLockedLine != null)
            return false;

        return true;
    }

    void HandleHintTargetConsumed(GridWavyLineMesh line)
    {
        if (line == null || line != hintedLine)
            return;

        hintLockedLine = line;
        ClearHintVisual();

        if (hintUnlockCR != null)
            StopCoroutine(hintUnlockCR);

        hintUnlockCR = StartCoroutine(WaitForHintLineFinish(line));
        RefreshHintUI();
        RefreshEraseUI();
    }

    IEnumerator WaitForHintLineFinish(GridWavyLineMesh line)
    {
        bool startedMoving = false;
        float waitMoveStartUntil = Time.unscaledTime + 0.25f;

        while (line != null)
        {
            if (line.IsMoving)
                startedMoving = true;

            if (startedMoving && !line.IsMoving)
                break;

            if (!startedMoving && Time.unscaledTime >= waitMoveStartUntil)
                break;

            yield return null;
        }

        hintLockedLine = null;
        hintUnlockCR = null;
        RefreshHintUI();
        RefreshEraseUI();
    }

    void StopHintTracking()
    {
        if (hintUnlockCR != null)
            StopCoroutine(hintUnlockCR);

        hintUnlockCR = null;
        hintLockedLine = null;
        RefreshEraseUI();
    }

    void FocusCameraOnHintedLine(GridWavyLineMesh line)
    {
        if (line == null || Camera.main == null)
            return;

        Vector3 focus = line.GetHintFocusWorldPosition();
        StartCameraFocus(focus);
    }

    int GetFreeEraseCount()
    {
        return Mathf.Max(0, PlayerPrefs.GetInt(PREF_FREE_ERASE_COUNT, DEFAULT_FREE_ERASE_COUNT));
    }

    bool TryConsumeFreeErase()
    {
        int count = GetFreeEraseCount();
        if (count <= 0)
        {
            RefreshEraseUI();
            return false;
        }

        PlayerPrefs.SetInt(PREF_FREE_ERASE_COUNT, count - 1);
        PlayerPrefs.Save();
        RefreshEraseUI();
        return true;
    }

    PostFreeEraseStep GetPostFreeEraseStep()
    {
        return (PostFreeEraseStep)PlayerPrefs.GetInt(PREF_POST_FREE_ERASE_STEP, 0);
    }

    void SetPostFreeEraseStep(PostFreeEraseStep step)
    {
        PlayerPrefs.SetInt(PREF_POST_FREE_ERASE_STEP, (int)step);
        PlayerPrefs.Save();
        RefreshEraseUI();
    }

    void GrantPostFreeEraseCharge()
    {
        if (AdService.IsRewardedReady())
        {
            AdService.ShowRewarded(
                onEarned: () =>
                {
                    if (!this) return;
                    SetPostFreeEraseStep(PostFreeEraseStep.Armed);
                },
                onClosed: RefreshEraseUI
            );
            return;
        }

        SetPostFreeEraseStep(PostFreeEraseStep.Armed);
    }

    void CacheEraseUIRefs()
    {
        if (eraseButtonIcon != null)
            return;

        Transform eraseRoot = FindChildRecursive(transform, "Erase - Item");
        if (eraseRoot == null)
            return;

        eraseButton = eraseRoot.GetComponent<Button>();
        eraseButtonIcon = eraseRoot.GetComponent<Image>();
        if (eraseButtonIcon != null && eraseDefaultSprite == null)
            eraseDefaultSprite = eraseButtonIcon.sprite;

        Transform badgeRoot = FindChildRecursive(eraseRoot, "Image");
        if (badgeRoot != null)
        {
            eraseCountBadgeImage = badgeRoot.GetComponent<Image>();
            eraseCountTextLegacy = badgeRoot.GetComponentInChildren<Text>(true);
            eraseCountTextTMP = badgeRoot.GetComponentInChildren<TMP_Text>(true);
        }
    }

    void RefreshEraseUI()
    {
        CacheEraseUIRefs();

        int freeCount = GetFreeEraseCount();
        bool hasFreeErase = freeCount > 0;
        bool eraseModeOn = GameManager.Instance != null && GameManager.Instance.EraseMode;
        PostFreeEraseStep step = GetPostFreeEraseStep();

        bool showBadge = false;
        string badgeText = "";

        if (hasFreeErase)
        {
            showBadge = true;
            badgeText = freeCount.ToString();
        }
        else if (!eraseModeOn && step == PostFreeEraseStep.Armed)
        {
            showBadge = true;
            badgeText = "1";
        }

        if (eraseButtonIcon != null)
        {
            if (eraseDefaultSprite == null)
                eraseDefaultSprite = eraseButtonIcon.sprite;

            eraseButtonIcon.sprite = eraseDefaultSprite;
        }

        if (eraseButton != null)
            eraseButton.interactable = CanClickEraseButton();

        if (eraseCountBadgeImage != null)
            eraseCountBadgeImage.gameObject.SetActive(showBadge);

        if (eraseCountTextLegacy != null)
        {
            eraseCountTextLegacy.text = badgeText;
            eraseCountTextLegacy.gameObject.SetActive(showBadge);
        }

        if (eraseCountTextTMP != null)
        {
            eraseCountTextTMP.text = badgeText;
            eraseCountTextTMP.gameObject.SetActive(showBadge);
        }
    }

    bool CanClickEraseButton()
    {
        if (GameManager.Instance == null)
            return false;

        if (GameManager.Instance.HintMode)
            return false;

        if (hintLockedLine != null)
            return false;

        return !GameManager.Instance.EraseMode;
    }

    void HandleEraseConsumed()
    {
        HideEraseTutorialHand();

        if (IsEraseTutorialDone())
            return;

        PlayerPrefs.SetInt(PREF_ERASE_TUTORIAL_DONE, 1);
        PlayerPrefs.Save();
    }

    bool IsEraseTutorialDone()
    {
        return PlayerPrefs.GetInt(PREF_ERASE_TUTORIAL_DONE, 0) == 1;
    }

    void TryShowEraseTutorial()
    {
        if (IsEraseTutorialDone())
            return;

        if (eraseTutorialHandPrefab == null)
            return;

        MoveCameraToBoardCenter();
        ShowEraseTutorialHand();
    }

    void MoveCameraToBoardCenter()
    {
        var grid = FindObjectOfType<GridManager>();
        var cam = Camera.main;
        if (grid == null || cam == null)
            return;

        Vector3 center = new Vector3(
            grid.origin.x + grid.width * grid.cellSize * 0.5f,
            grid.origin.y + grid.height * grid.cellSize * 0.5f,
            0f
        );

        StartCameraFocus(center);
    }

    void ShowEraseTutorialHand()
    {
        var cam = Camera.main;
        if (cam == null || eraseTutorialHandPrefab == null)
            return;

        if (eraseTutorialHandInstance == null)
        {
            var spawned = Instantiate((Object)eraseTutorialHandPrefab);
            eraseTutorialHandInstance = spawned as GameObject;
            if (eraseTutorialHandInstance == null && spawned is Component component)
                eraseTutorialHandInstance = component.gameObject;

            if (eraseTutorialHandInstance == null)
            {
                Destroy(spawned);
                Debug.LogWarning("[PanelGamePlay] Erase tutorial hand prefab is not a GameObject.");
                return;
            }

            eraseTutorialHandInstance.name = $"{eraseTutorialHandPrefab.name}_EraseTutorial";
        }

        Transform hand = eraseTutorialHandInstance.transform;
        hand.SetParent(cam.transform, false);
        hand.localPosition = new Vector3(0f, 0f, 10f);
        hand.localRotation = Quaternion.identity;
        hand.localScale = eraseTutorialHandPrefab.transform.localScale;

        SetTutorialHandSorting(eraseTutorialHandInstance, 500);
        eraseTutorialHandInstance.SetActive(true);
        SetEraseTutorialTextVisible(true);
    }

    void HideEraseTutorialHand()
    {
        if (eraseTutorialHandInstance == null)
        {
            SetEraseTutorialTextVisible(false);
            return;
        }

        Destroy(eraseTutorialHandInstance);
        eraseTutorialHandInstance = null;
        SetEraseTutorialTextVisible(false);
    }

    void SetTutorialHandSorting(GameObject hand, int sortingOrder)
    {
        if (hand == null)
            return;

        var renderers = hand.GetComponentsInChildren<Renderer>(true);
        foreach (var renderer in renderers)
            renderer.sortingOrder = sortingOrder;
    }

    void CacheEraseTutorialText()
    {
        if (eraseTutorialTextRoot != null)
            return;

        eraseTutorialTextRoot = FindChildRecursive(transform, "EraseTutorialsTxt");
    }

    void SetEraseTutorialTextVisible(bool visible)
    {
        CacheEraseTutorialText();
        if (eraseTutorialTextRoot != null)
            eraseTutorialTextRoot.gameObject.SetActive(visible);
    }

    void StartCameraFocus(Vector3 target)
    {
        StopCameraFocus();
        cameraMoveCR = StartCoroutine(SmoothFocusCameraCR(target));
    }

    void StopCameraFocus()
    {
        if (cameraMoveCR != null)
            StopCoroutine(cameraMoveCR);

        cameraMoveCR = null;
    }

    IEnumerator SmoothFocusCameraCR(Vector3 target)
    {
        Camera cam = Camera.main;
        if (cam == null)
            yield break;

        BoardPanController pan = cam.GetComponent<BoardPanController>();
        if (pan != null)
            pan.Lock(true);

        Vector3 start = cam.transform.position;
        Vector3 end = new Vector3(target.x, target.y, start.z);

        float duration = Mathf.Max(0.01f, cameraFocusDuration);
        AnimationCurve ease = cameraFocusEase;
        if (ease == null || ease.length == 0)
            ease = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        float t = 0f;
        while (t < 1f)
        {
            t += Time.unscaledDeltaTime / duration;
            float k = ease.Evaluate(Mathf.Clamp01(t));
            cam.transform.position = Vector3.Lerp(start, end, k);
            yield return null;
        }

        cam.transform.position = end;

        if (pan != null)
        {
            pan.SetTargetPosition(end, false);
            pan.Lock(false);
        }

        cameraMoveCR = null;
    }
}
