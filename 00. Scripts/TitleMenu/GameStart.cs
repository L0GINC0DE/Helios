using System;
using System.Collections;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameStart : MonoBehaviour
{
    private const string StartupTutorialSeenKey = "Tutorial.StartupSeen";

    public GameObject circleTransition;
    private SpriteRenderer circle;
    public Transform startUI;
    [SerializeField] private string songSelectSceneName = "01. Scene/SongSelect";
    [SerializeField] private string tutorialSceneName = "01. Scene/SSTutorial";

    private void Awake()
    {
        circle = circleTransition.GetComponent<SpriteRenderer>();
    }

    public void OnClick()
    {
        StartCoroutine(CircleTransition());
    }

    private IEnumerator CircleTransition()
    {
        circle.sortingLayerName = "Transitions";
        yield return circleTransition.transform.DOScale(new Vector3(44f, 44f, 0f), 1.3f).WaitForCompletion();
        yield return circle.DOColor(Color.black, 1f).WaitForCompletion();
        SceneManager.LoadScene(GetStartSceneName());
    }

    private string GetStartSceneName()
    {
        if (PlayerPrefs.GetInt(StartupTutorialSeenKey, 0) != 0)
            return songSelectSceneName;

        PlayerPrefs.SetInt(StartupTutorialSeenKey, 1);
        PlayerPrefs.Save();
        return tutorialSceneName;
    }

    public void Pick()
    {
        startUI.DOLocalMoveX(-550, 0.3f).SetEase(Ease.OutCubic);
    }
    public void NoPick()
    {
        startUI.DOLocalMoveX(-588.62f, 0.3f).SetEase(Ease.OutCubic);
    }
}
