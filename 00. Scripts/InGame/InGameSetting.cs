using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

public class InGameSetting : MonoBehaviour
{
    public GameObject setting;
    [SerializeField] private JudgeText judgeText;
    [SerializeField] private GameObject judgeParticlesRoot;

    [Header("Black Hole Animation")]
    [SerializeField] private float openScale = 7.85f;
    [SerializeField] private float animationDuration = 0.48f;
    [SerializeField] private float closeDuration = 0.35f;

    [Header("Tutorial")]
    [SerializeField] private TutorialPresenter tutorialPresenter;
    [SerializeField] private int tutorialSettingsPage = 17;
    [SerializeField] private Canvas settingCanvas;
    [SerializeField] private string tutorialSortingLayer = "Default";
    [SerializeField] private string normalSortingLayer = "Setting";

    public bool Showing = false;
    public static bool IsOpen { get; private set; }

    private Tween settingTween;
    private bool musicWasPlaying;

    private void Awake()
    {
        if (tutorialPresenter == null)
            tutorialPresenter = FindFirstObjectByType<TutorialPresenter>();

        CacheSettingCanvas();

        IsOpen = false;
        SetSettingVisible(false, true);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ToggleSettings();
        }
    }

    private void OnDisable()
    {
        settingTween?.Kill();

        if (Showing)
            ResumeGame();

        IsOpen = false;
    }

    public void ToggleSettings()
    {
        if (Showing)
            CloseSettings();
        else
            OpenSettings();
    }

    public void OpenSettings()
    {
        SetSettingVisible(true, false, () => tutorialPresenter?.AdvanceFromActionPage(tutorialSettingsPage));
    }

    public void CloseSettings()
    {
        SetSettingVisible(false, false);
    }

    public void UseTutorialSortingLayer()
    {
        SetSettingCanvasSortingLayer(tutorialSortingLayer);
    }

    public void UseNormalSortingLayer()
    {
        SetSettingCanvasSortingLayer(normalSortingLayer);
    }

    public void HideForTutorialInstant()
    {
        settingTween?.Kill();
        Showing = false;
        IsOpen = false;
        musicWasPlaying = false;

        if (setting != null)
        {
            setting.transform.localScale = Vector3.zero;
            setting.SetActive(false);
        }
    }

    private void SetSettingVisible(bool show, bool instant)
    {
        SetSettingVisible(show, instant, null);
    }

    private void SetSettingVisible(bool show, bool instant, TweenCallback onShown)
    {
        if (setting == null)
        {
            Debug.LogWarning("InGameSetting: setting UI is missing.");
            return;
        }

        settingTween?.Kill();
        Showing = show;
        IsOpen = show;

        if (show)
        {
            setting.SetActive(true);
            judgeText?.ClearText();
            SetJudgeParticlesVisible(false);
            PauseGame();
        }
        else if (!instant)
        {
            SetJudgeParticlesVisible(true);
            ResumeGame();
        }

        Vector3 targetScale = show ? Vector3.one * openScale : Vector3.zero;

        if (instant)
        {
            setting.transform.localScale = targetScale;
            setting.SetActive(show);
            SetJudgeParticlesVisible(!show);
            return;
        }

        if (show)
        {
            setting.transform.localScale = Vector3.zero;

            settingTween = setting.transform
                .DOScale(targetScale, animationDuration)
                .SetEase(Ease.OutExpo)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    setting.transform.localScale = targetScale;
                    onShown?.Invoke();
                });
            return;
        }

        settingTween = setting.transform
            .DOScale(targetScale, closeDuration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() => setting.SetActive(false));
    }

    private void PauseGame()
    {
        musicWasPlaying = SoundManager.instance != null
            && SoundManager.instance.audioSource != null
            && SoundManager.instance.audioSource.isPlaying;

        if (musicWasPlaying)
            SoundManager.instance.audioSource.Pause();

        Time.timeScale = 0f;
    }

    private void ResumeGame()
    {
        if (TutorialPresenter.IsTutorialPaused)
        {
            musicWasPlaying = false;
            return;
        }

        Time.timeScale = 1f;

        if (musicWasPlaying
            && SoundManager.instance != null
            && SoundManager.instance.audioSource != null)
        {
            SoundManager.instance.audioSource.UnPause();
        }

        musicWasPlaying = false;
    }

    private void SetJudgeParticlesVisible(bool visible)
    {
        judgeText?.ClearText();

        if (judgeParticlesRoot != null)
            judgeParticlesRoot.SetActive(visible);
    }

    private void CacheSettingCanvas()
    {
        if (settingCanvas != null)
            return;

        if (setting != null)
            settingCanvas = setting.GetComponentInParent<Canvas>(true);
    }

    private void SetSettingCanvasSortingLayer(string sortingLayerName)
    {
        CacheSettingCanvas();

        if (settingCanvas == null || string.IsNullOrEmpty(sortingLayerName))
            return;

        settingCanvas.overrideSorting = true;
        settingCanvas.sortingLayerName = sortingLayerName;
    }

    private void OnDestroy()
    {
        if (Showing)
            ResumeGame();

        UseNormalSortingLayer();
        IsOpen = false;
    }
}
