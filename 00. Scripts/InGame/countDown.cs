using System;
using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class countDown : MonoBehaviour
{
    private float timer;
    public TextMeshProUGUI text;
    public GameObject panel;
    public Image image;
    [Header("Result")]
    [SerializeField] private Image resultPanel;
    [SerializeField] private TextMeshProUGUI accuracyText;
    [SerializeField] private TextMeshProUGUI resultComboText;
    [SerializeField] private float resultDisplaySeconds = 6f;
    [SerializeField] private bool returnOnAnyKey = true;
    [SerializeField] private GameObject resultDetail;
    [SerializeField] private GameObject resultTitle;
    [SerializeField] private GameObject resultImage;
    [Header("Result Grade")]
    [SerializeField] private Image resultGradeImage;
    [SerializeField] private Sprite resultGradeS;
    [SerializeField] private Sprite resultGradeA;
    [SerializeField] private Sprite resultGradeB;
    [SerializeField] private Sprite resultGradeC;
    [SerializeField] private Sprite resultGradeD;
    [SerializeField, Range(0f, 100f)] private float sGradeAccuracy = 95f;
    [SerializeField, Range(0f, 100f)] private float aGradeAccuracy = 90f;
    [SerializeField, Range(0f, 100f)] private float bGradeAccuracy = 80f;
    [SerializeField, Range(0f, 100f)] private float cGradeAccuracy = 70f;

    private bool isStart = false;
    private bool isReturningToMenu = false;
    private bool resultSaved = false;
    
    private AudioSource audioSource;
    private void Awake()
    {
        Time.timeScale = 0f;
        StartCoroutine(Transition());
        Time.timeScale = 1f;
    }

    private void Start()
    {
        if (SoundManager.instance != null)
            audioSource = SoundManager.instance.audioSource;
    }

    private void Update()
    {
        timer += Time.deltaTime * 2;
        if (timer <= 1f)
        {
            text.text = "3";
        }
        else if (timer <= 2f)
        {
            text.text = "2";
        }
        else if (timer <= 3f)
        {
            text.text = "1";
        }
        else if (timer <= 4f)
        {
            text.text = "GO!";
        }
        else if (timer <= 5f)
        {
            text.gameObject.SetActive(false);
            panel.SetActive(false);
        }

        if (audioSource == null)
        {
            if (SoundManager.instance != null)
                audioSource = SoundManager.instance.audioSource;

            return;
        }

        if (audioSource.isPlaying)
        {
            isStart = true;
        }
        
        if (!audioSource.isPlaying && isStart && !isReturningToMenu && !InGameSetting.IsOpen && !TutorialPresenter.IsTutorialPaused)
        {
            StartCoroutine(ReturnToMenu());
        }

        /*if (Input.GetKeyDown(KeyCode.Escape))
        {
            StartCoroutine(PlayResultAnimation());
        }*/
    }

    private IEnumerator ReturnToMenu()
    {
        isReturningToMenu = true;
        ShowResult();
        yield return WaitForResultDismiss();
        yield return image.DOFade(1f, 2f).WaitForCompletion();
        SceneManager.LoadScene("01. Scene/SongSelect");
    }

    private IEnumerator Transition()
    {
        yield return image.DOFade(0f, 2f).WaitForCompletion();
    }

    private void ShowResult()
    {
        if (resultPanel != null)
            resultPanel.DOFade(0.8f, 1.4f).WaitForCompletion();

        if (!resultSaved && JudgeManager.instance != null)
        {
            JudgeManager.instance.FinalizePendingJudges();
            JudgeManager.instance.SaveResult();
            resultSaved = true;
        }

        UpdateResultTexts();
    }

    private IEnumerator WaitForResultDismiss()
    {
        yield return null;

        float elapsed = 0f;
        while (elapsed < resultDisplaySeconds)
        {
            if (returnOnAnyKey && Input.anyKeyDown)
                break;

            elapsed += Time.deltaTime;
            yield return null;
        }
    }

    private void UpdateResultTexts()
    {
        FindResultTexts();

        if (JudgeManager.instance == null)
        {
            if (accuracyText != null)
                accuracyText.text = "Rate : -";

            if (resultComboText != null)
                resultComboText.text = "Combo : -";

            UpdateResultGradeImage(0f);
            return;
        }

        float accuracy = JudgeManager.instance.AccuracyPercent;

        if (accuracyText != null)
            accuracyText.text = $"Rate : {accuracy:F2}%";

        if (resultComboText != null)
            resultComboText.text = $"Combo : {JudgeManager.instance.MaxCombo}";

        UpdateResultGradeImage(accuracy);
        StartCoroutine(PlayResultAnimation());
    }

    private void UpdateResultGradeImage(float accuracy)
    {
        if (resultGradeImage == null && resultImage != null)
            resultGradeImage = resultImage.GetComponent<Image>();

        if (resultGradeImage == null)
            return;

        Sprite gradeSprite = GetResultGradeSprite(accuracy);
        resultGradeImage.sprite = gradeSprite;
        resultGradeImage.preserveAspect = true;
        resultGradeImage.enabled = gradeSprite != null;
    }

    private Sprite GetResultGradeSprite(float accuracy)
    {
        if (accuracy >= sGradeAccuracy)
            return resultGradeS;

        if (accuracy >= aGradeAccuracy)
            return resultGradeA;

        if (accuracy >= bGradeAccuracy)
            return resultGradeB;

        if (accuracy >= cGradeAccuracy)
            return resultGradeC;

        return resultGradeD;
    }

    private void FindResultTexts()
    {
        if (resultPanel == null)
            return;

        TextMeshProUGUI[] texts = resultPanel.GetComponentsInChildren<TextMeshProUGUI>(true);
        foreach (TextMeshProUGUI targetText in texts)
        {
            if (targetText.gameObject.name == "Rate")
                accuracyText = targetText;
            else if (targetText.gameObject.name == "Combo")
                resultComboText = targetText;
        }
    }

    private IEnumerator PlayResultAnimation()
    {
        if (resultPanel != null)
            yield return resultPanel.DOFade(0.8f, 0.45f).WaitForCompletion();

        if (resultTitle != null)
            yield return resultTitle.transform.DOMoveY(4f, 0.4f).SetEase(Ease.OutCirc).WaitForCompletion();

        if (resultDetail != null)
            yield return resultDetail.transform.DOMoveX(0.9f, 0.4f).SetEase(Ease.OutCirc).WaitForCompletion();

        if (resultImage != null)
            yield return resultImage.transform.DOMoveX(-3.85f, 0.4f).SetEase(Ease.OutCirc).WaitForCompletion();
    }
}
