using UnityEngine;
using UnityEngine.SceneManagement;

public class TutorialPresenter : MonoBehaviour
{
    public static bool IsTutorialPaused { get; private set; }
    public const string ResumePagePrefsKey = "Tutorial.ResumePage";

    public TutorialSO tutorialSo;
    [SerializeField] private Transform tutorialRoot;
    [SerializeField] private int startPage;
    [SerializeField] private int endPage = -1;
    [SerializeField] private int[] actionRequiredPages;
    [SerializeField] private int[] pauseGamePages;
    [SerializeField] private int firstGimmickTutorialPage = 11;
    [SerializeField] private int gimmickTutorialCount = 5;
    [SerializeField] private int timedAdvancePage = 15;
    [SerializeField] private int timedAdvanceNextPage = 16;
    [SerializeField] private float timedAdvanceSongBeat = 50f;
    [SerializeField] private InGameSetting inGameSetting;
    [SerializeField] private int settingCanvasDefaultPage = 18;
    [SerializeField] private int settingCanvasRestorePage = 22;
    [SerializeField] private int exitAfterPage = -1;
    [SerializeField] private string exitSceneName;

    private GameObject[] tutorialPages;
    private int currentPage;
    private int lastPage;
    private bool waitingForRequiredAction;
    private bool waitingForGimmickTrigger;
    private bool waitingForTimedAdvance;
    private bool tutorialPausedGame;
    private bool audioWasPlaying;
    private int pendingGimmickTutorial = -1;
    private float pendingGimmickTutorialBeat;
    private readonly bool[] shownGimmickTutorials = new bool[5];

    private void Start()
    {
        if (tutorialSo == null || tutorialSo.tutorialPanels == null || tutorialSo.tutorialPanels.Length == 0)
        {
            Debug.LogWarning("TutorialSO or tutorial panels are not assigned.", this);
            return;
        }

        if (tutorialRoot == null)
        {
            tutorialRoot = transform;
        }

        if (inGameSetting == null)
        {
            inGameSetting = FindFirstObjectByType<InGameSetting>();
        }

        if (PlayerPrefs.HasKey(ResumePagePrefsKey))
        {
            tutorialSo.currentPage = PlayerPrefs.GetInt(ResumePagePrefsKey);
            PlayerPrefs.DeleteKey(ResumePagePrefsKey);
        }
        else if (startPage == 0)
        {
            tutorialSo.currentPage = 0;
        }

        lastPage = endPage < 0 ? tutorialSo.tutorialPanels.Length - 1 : endPage;
        startPage = Mathf.Clamp(startPage, 0, tutorialSo.tutorialPanels.Length - 1);
        lastPage = Mathf.Clamp(lastPage, startPage, tutorialSo.tutorialPanels.Length - 1);
        currentPage = Mathf.Clamp(tutorialSo.currentPage, startPage, lastPage);
        tutorialPages = new GameObject[tutorialSo.tutorialPanels.Length];

        for (int i = startPage; i <= lastPage; i++)
        {
            if (tutorialSo.tutorialPanels[i] == null)
            {
                continue;
            }

            tutorialPages[i] = Instantiate(tutorialSo.tutorialPanels[i], tutorialRoot);
            tutorialPages[i].SetActive(i == currentPage);
        }

        if (IsGimmickTutorialPage(currentPage))
        {
            SetPageActive(currentPage, false);
            waitingForGimmickTrigger = true;
            ResumeGameIfPaused();
            return;
        }

        ApplyPauseForCurrentPage();
    }

    private void Update()
    {
        if (tutorialPages == null)
        {
            return;
        }

        if (waitingForGimmickTrigger)
        {
            TryShowPendingGimmickTutorial();
            return;
        }

        if (waitingForTimedAdvance)
        {
            TryTimedAdvance();
            return;
        }

        if (!Input.anyKeyDown)
        {
            return;
        }

        if (IsActionRequiredPage(currentPage))
        {
            HideRequiredActionPage(currentPage);
            return;
        }

        if (currentPage == timedAdvancePage)
        {
            BeginTimedAdvance();
            return;
        }

        ShowPage(currentPage + 1);
    }

    public void HideRequiredActionPage(int page)
    {
        if (tutorialPages == null || currentPage != page || !IsActionRequiredPage(currentPage))
        {
            return;
        }

        SetPageActive(currentPage, false);
        waitingForRequiredAction = true;
        ResumeGameIfPaused();
    }

    public void AdvanceFromRequiredAction()
    {
        if (tutorialPages == null || !waitingForRequiredAction || !IsActionRequiredPage(currentPage))
        {
            return;
        }

        waitingForRequiredAction = false;
        ShowPage(currentPage + 1);
    }

    public void AdvanceFromRequiredAction(int page)
    {
        if (currentPage != page)
        {
            return;
        }

        AdvanceFromRequiredAction();
    }

    public bool IsCurrentPage(int page)
    {
        return tutorialPages != null && currentPage == page;
    }

    public bool AdvanceFromActionPage(int page)
    {
        if (tutorialPages == null || currentPage != page || !IsActionRequiredPage(currentPage))
        {
            return false;
        }

        waitingForRequiredAction = false;
        ShowPage(currentPage + 1);
        return true;
    }

    public void CompleteRequiredActionForSceneChange(int page)
    {
        if (tutorialPages == null || currentPage != page || !IsActionRequiredPage(currentPage))
        {
            return;
        }

        SetPageActive(currentPage, false);
        waitingForRequiredAction = false;
        tutorialSo.currentPage = currentPage + 1;
        ResumeGameIfPaused();
    }

    public bool ScheduleGimmickTutorial(int noteGimmick, float delayBeat)
    {
        if (tutorialPages == null || !IsWaitingForGimmickTutorial(noteGimmick))
        {
            return false;
        }

        if (pendingGimmickTutorial >= 0)
        {
            return pendingGimmickTutorial == noteGimmick;
        }

        pendingGimmickTutorial = noteGimmick;
        float currentBeat = NoteManager.instance != null ? NoteManager.instance.CurrentBeat : 0f;
        pendingGimmickTutorialBeat = currentBeat + Mathf.Max(0f, delayBeat);
        return true;
    }

    public bool ShowGimmickTutorial(int noteGimmick)
    {
        if (tutorialPages == null || noteGimmick < 0 || noteGimmick >= shownGimmickTutorials.Length)
        {
            return false;
        }

        int page = firstGimmickTutorialPage + noteGimmick;
        if (!waitingForGimmickTrigger || currentPage != page || shownGimmickTutorials[noteGimmick])
        {
            return false;
        }

        shownGimmickTutorials[noteGimmick] = true;
        waitingForGimmickTrigger = false;
        pendingGimmickTutorial = -1;
        SetPageActive(currentPage, true);
        PauseGameForTutorial();
        return true;
    }

    private void ShowPage(int page)
    {
        if (page > lastPage)
        {
            SetPageActive(currentPage, false);
            RestoreSettingCanvasSortingLayerIfNeeded();
            ResumeGameIfPaused();
            LoadExitSceneIfNeeded();
            return;
        }

        SetPageActive(currentPage, false);
        currentPage = page;
        tutorialSo.currentPage = currentPage;
        waitingForTimedAdvance = false;

        if (IsGimmickTutorialPage(currentPage))
        {
            waitingForGimmickTrigger = true;
            pendingGimmickTutorial = -1;
            ResumeGameIfPaused();
            return;
        }

        SetPageActive(currentPage, true);
        ApplySettingCanvasSortingLayerForCurrentPage();
        ApplyPauseForCurrentPage();
    }

    private void BeginTimedAdvance()
    {
        SetPageActive(currentPage, false);
        waitingForTimedAdvance = true;
        ResumeGameIfPaused();
    }

    private void TryTimedAdvance()
    {
        if (GetSongBeat() < timedAdvanceSongBeat)
        {
            return;
        }

        waitingForTimedAdvance = false;
        ShowPage(timedAdvanceNextPage);
    }

    private float GetSongBeat()
    {
        if (SoundManager.instance == null || SoundManager.instance.audioSource == null || NoteManager.instance == null)
        {
            return 0f;
        }

        return SoundManager.instance.audioSource.time / NoteManager.instance.BeatTime;
    }

    private void SetPageActive(int page, bool active)
    {
        if (page < 0 || page >= tutorialPages.Length || tutorialPages[page] == null)
        {
            return;
        }

        tutorialPages[page].SetActive(active);
    }

    private bool IsActionRequiredPage(int page)
    {
        if (actionRequiredPages == null)
        {
            return false;
        }

        for (int i = 0; i < actionRequiredPages.Length; i++)
        {
            if (actionRequiredPages[i] == page)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsGimmickTutorialPage(int page)
    {
        return page >= firstGimmickTutorialPage && page < firstGimmickTutorialPage + gimmickTutorialCount;
    }

    private bool IsWaitingForGimmickTutorial(int noteGimmick)
    {
        if (noteGimmick < 0 || noteGimmick >= shownGimmickTutorials.Length)
        {
            return false;
        }

        int page = firstGimmickTutorialPage + noteGimmick;
        return waitingForGimmickTrigger && currentPage == page && !shownGimmickTutorials[noteGimmick];
    }

    private void TryShowPendingGimmickTutorial()
    {
        if (pendingGimmickTutorial < 0 || NoteManager.instance == null)
        {
            return;
        }

        if (NoteManager.instance.CurrentBeat < pendingGimmickTutorialBeat)
        {
            return;
        }

        ShowGimmickTutorial(pendingGimmickTutorial);
    }

    private void ApplyPauseForCurrentPage()
    {
        if (IsPauseGamePage(currentPage))
            PauseGameForTutorial();
        else
            ResumeGameIfPaused();
    }

    private void ApplySettingCanvasSortingLayerForCurrentPage()
    {
        if (currentPage == settingCanvasDefaultPage)
        {
            inGameSetting?.UseTutorialSortingLayer();
            inGameSetting?.HideForTutorialInstant();
        }
    }

    private void RestoreSettingCanvasSortingLayerIfNeeded()
    {
        if (currentPage == settingCanvasRestorePage)
            inGameSetting?.UseNormalSortingLayer();
    }

    private void LoadExitSceneIfNeeded()
    {
        if (currentPage != exitAfterPage || string.IsNullOrEmpty(exitSceneName))
        {
            return;
        }

        SceneManager.LoadScene(exitSceneName);
    }

    private bool IsPauseGamePage(int page)
    {
        if (pauseGamePages == null)
        {
            return false;
        }

        for (int i = 0; i < pauseGamePages.Length; i++)
        {
            if (pauseGamePages[i] == page)
            {
                return true;
            }
        }

        return false;
    }

    private void PauseGameForTutorial()
    {
        if (tutorialPausedGame)
        {
            return;
        }

        AudioSource audioSource = SoundManager.instance != null ? SoundManager.instance.audioSource : null;
        audioWasPlaying = audioSource != null && audioSource.isPlaying;

        if (audioWasPlaying)
            audioSource.Pause();

        Time.timeScale = 0f;
        tutorialPausedGame = true;
        IsTutorialPaused = true;
    }

    private void ResumeGameIfPaused()
    {
        if (!tutorialPausedGame)
        {
            return;
        }

        Time.timeScale = 1f;

        AudioSource audioSource = SoundManager.instance != null ? SoundManager.instance.audioSource : null;
        if (audioWasPlaying && audioSource != null)
            audioSource.UnPause();

        audioWasPlaying = false;
        tutorialPausedGame = false;
        IsTutorialPaused = false;
    }

    private void OnDisable()
    {
        inGameSetting?.UseNormalSortingLayer();
        ResumeGameIfPaused();
    }
}
