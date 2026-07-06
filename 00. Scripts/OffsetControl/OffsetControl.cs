using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OffsetControl : MonoBehaviour
{
    private const string OffsetKey = "offset";
    private const float DefaultBeat = 60f / 100f;
    private const int SampleCount = 8;

    private AudioSource audioSource;
    private bool initialized;
    private float timer;
    private int lastPlayedBeat = -1;
    private bool isReturningToMainMenu;

    [Header("AudioClip")]
    public AudioClip drum;
    public AudioClip snare;

    public GameObject panel;
    public int beat;
    public List<float> offsetList = new();

    [Header("TextMesh")]
    public TextMeshProUGUI offsetText;
    public TextMeshProUGUI summaryText;
    
    public GameObject transition;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        transition.transform.DOScale(new Vector3(0f, 0f, 0f), 1.5f).SetUpdate(true);
        Time.timeScale = 0f;
    }

    private void Update()
    {
        if (Input.anyKeyDown && !initialized)
        {
            Time.timeScale = 1f;
            initialized = true;

            if (panel != null)
                panel.SetActive(false);

            return;
        }

        if (!initialized) return;

        timer = Time.timeSinceLevelLoad;
        beat = Mathf.FloorToInt(timer / DefaultBeat);

        if (Input.anyKeyDown)
        {
            AddOffsetSample();
        }

        if (offsetList.Count >= SampleCount && !isReturningToMainMenu)
        {
            SaveAverageOffset();
        }

        if (beat == lastPlayedBeat)
            return;

        lastPlayedBeat = beat;

        beat %= 4;

        if (beat == 0)
            PlaySnare();
        else
            PlayDrum();
    }

    private void AddOffsetSample()
    {
        float snareInterval = DefaultBeat * 4f;
        float nearestSnareTime = Mathf.Round(timer / snareInterval) * snareInterval;
        float offset = timer - nearestSnareTime;

        offsetList.Add(offset);

        if (offsetText != null)
            offsetText.text = $"{offset * 1000f:F0}ms";
    }

    private void SaveAverageOffset()
    {
        isReturningToMainMenu = true;
        float averageOffset = offsetList.Average();

        if (offsetText != null)
            offsetText.text = $"평균 : {averageOffset * 1000f:F0}ms";

        if (summaryText != null)
            summaryText.text = "오프셋 저장됨";

        Time.timeScale = 0f;
        PlayerPrefs.SetFloat(OffsetKey, averageOffset);
        PlayerPrefs.Save();
        StartCoroutine(BackToMainMenu());
    }

    private void PlayDrum()
    {
        if (audioSource == null || drum == null) return;

        audioSource.clip = drum;
        audioSource.Play();
    }

    private void PlaySnare()
    {
        if (audioSource == null || snare == null) return;

        audioSource.clip = snare;
        audioSource.Play();
    }

    private IEnumerator BackToMainMenu()
    {
        yield return new WaitForSecondsRealtime(3f);
        yield return transition.transform.DOScale(new Vector3(30f, 30f, 0f), 1.5f).SetUpdate(true).WaitForCompletion();
        Time.timeScale = 1f;
        SceneManager.LoadScene("01. Scene/SongSelect");
    }

    private void OnDisable()
    {
        Time.timeScale = 1f;
    }
}
