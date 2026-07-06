using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;

public class ClickSong : MonoBehaviour
{
    public RectTransform rectTransform;
    public GameObject imagePanel;
    public Image screenPanel;
    public Image playImage;

    private bool clickedOnce;
    private bool isLoadingScene;
    private int selectedFrame = -1;
    private Vector2 originalAnchoredPosition;

    public Transform[] transitionObject;

    [Header("Scene")]
    [SerializeField] private string targetSceneName = "01. Scene/InGame";

    [Header("Tutorial")]
    [SerializeField] private TutorialPresenter tutorialPresenter;
    [SerializeField] private int tutorialSongSelectPage = 8;
    [SerializeField] private int[] blockedTutorialPages = { 4 };
    [SerializeField] private bool saveMenuSelectedSong = true;

    private void Awake()
    {
        if (tutorialPresenter == null)
            tutorialPresenter = FindFirstObjectByType<TutorialPresenter>();
    }

    private void Update()
    {
        if (!clickedOnce || isLoadingScene)
            return;

        if (Time.frameCount == selectedFrame)
            return;

        if (Input.GetMouseButtonDown(0) && IsPointerOnEmptyArea())
            CancelSelection();
    }

    public void Click()
    {
        if (IsSongSelectionBlockedByTutorial())
            return;

        if (isLoadingScene)
            return;

        if (clickedOnce)
        {
            isLoadingScene = true;
            tutorialPresenter?.CompleteRequiredActionForSceneChange(tutorialSongSelectPage);
            if (saveMenuSelectedSong)
                SaveCurrentSongSelection();
            FadeOutCurrentSong();
            StartCoroutine(Transition());
            return;
        }

        tutorialPresenter?.HideRequiredActionPage(tutorialSongSelectPage);
        clickedOnce = true;
        selectedFrame = Time.frameCount;
        originalAnchoredPosition = rectTransform.anchoredPosition;
        LowerCurrentSongVolume();
        imagePanel.SetActive(true);
        screenPanel.gameObject.SetActive(true);
        screenPanel.DOFade(0.85f, 0.5f).SetEase(Ease.OutQuint);
        rectTransform.DOAnchorPos(GetAnchoredPositionForWorldCenter(), 0.5f).SetEase(Ease.OutQuint);
        playImage.DOFade(1, 0.5f).SetEase(Ease.OutQuint);
    }

    public void CancelSelection()
    {
        if (!clickedOnce || isLoadingScene)
            return;

        clickedOnce = false;
        RestoreCurrentSongVolume();
        rectTransform.DOKill();
        screenPanel.DOKill();
        playImage.DOKill();

        rectTransform.DOAnchorPos(originalAnchoredPosition, 0.5f).SetEase(Ease.OutQuint);
        playImage.DOFade(0f, 0.25f).SetEase(Ease.OutQuint);
        screenPanel
            .DOFade(0f, 0.25f)
            .SetEase(Ease.OutQuint)
            .OnComplete(() =>
            {
                screenPanel.gameObject.SetActive(false);
                imagePanel.SetActive(false);
            });
    }

    private IEnumerator Transition()
    {
        TransitionAnimation();
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene(targetSceneName);
    }
    
    public void TransitionAnimation()
    {
        transitionObject[0].DOMoveX(0f, 0.3f);
        transitionObject[1].DOMoveX(0f, 0.5f);
        transitionObject[2].DOMoveX(0f, 0.7f);
        transitionObject[3].DOMoveX(0f, 1f);
    }

    private void FadeOutCurrentSong()
    {
        MusicSource musicSource = FindFirstObjectByType<MusicSource>();
        if (musicSource != null)
            musicSource.FadeOutCurrentSong();
    }

    private void LowerCurrentSongVolume()
    {
        MusicSource musicSource = FindFirstObjectByType<MusicSource>();
        if (musicSource != null)
            musicSource.LowerCurrentSongVolume();
    }

    private void RestoreCurrentSongVolume()
    {
        MusicSource musicSource = FindFirstObjectByType<MusicSource>();
        if (musicSource != null)
            musicSource.RestoreCurrentSongVolume();
    }

    private void SaveCurrentSongSelection()
    {
        MusicSource musicSource = FindFirstObjectByType<MusicSource>();
        if (musicSource == null)
            return;

        SongSelection.Select(musicSource.GetCurrentSelectedSong());
    }

    private bool IsPointerOnEmptyArea()
    {
        if (EventSystem.current == null)
            return true;

        PointerEventData eventData = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        foreach (RaycastResult result in results)
        {
            if (IsOwnSelectableArea(result.gameObject))
                return false;
        }

        return true;
    }

    private bool IsOwnSelectableArea(GameObject target)
    {
        if (target == null)
            return false;

        Transform targetTransform = target.transform;
        return targetTransform == rectTransform
               || targetTransform.IsChildOf(rectTransform)
               || (imagePanel != null && targetTransform.IsChildOf(imagePanel.transform));
    }

    private bool IsSongSelectionBlockedByTutorial()
    {
        if (tutorialPresenter == null || blockedTutorialPages == null)
            return false;

        for (int i = 0; i < blockedTutorialPages.Length; i++)
        {
            if (tutorialPresenter.IsCurrentPage(blockedTutorialPages[i]))
                return true;
        }

        return false;
    }

    private Vector2 GetAnchoredPositionForWorldCenter()
    {
        RectTransform parentRectTransform = rectTransform.parent as RectTransform;
        if (parentRectTransform == null)
            return rectTransform.anchoredPosition;

        Vector3 worldDelta = Vector3.zero - rectTransform.position;
        Vector3 localDelta = parentRectTransform.InverseTransformVector(worldDelta);
        return rectTransform.anchoredPosition + new Vector2(localDelta.x, localDelta.y);
    }
}
