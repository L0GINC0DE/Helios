using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Restart : MonoBehaviour
{
    public GameObject restartButton;
    public GameObject transition;
    [SerializeField] private TutorialPresenter tutorialPresenter;
    [SerializeField] private int blockedTutorialPage = 22;
    private bool isRestarting = false;
    
    private Sequence resetSequence;

    private void Awake()
    {
        if (tutorialPresenter == null)
            tutorialPresenter = FindFirstObjectByType<TutorialPresenter>();
    }

    public void OnClickRestart()
    {
        if (tutorialPresenter != null && tutorialPresenter.IsCurrentPage(blockedTutorialPage))
            return;

        if (isRestarting)
            return;

        isRestarting = true;
        resetSequence?.Kill();

        resetSequence = DOTween.Sequence().SetUpdate(true);

        if (restartButton != null)
        {
            resetSequence.Append(restartButton.transform
                .DOMoveY(11f, 0.6f)
                .SetEase(Ease.OutExpo));
            resetSequence.Append(restartButton.transform
                .DOMoveY(-10f, 0.5f)
                .SetEase(Ease.InExpo));
        }
        if (transition != null)
        {
            resetSequence.Append(transition.transform
                .DOScaleX(30f, 0.5f)
                .SetEase(Ease.InExpo));
        }

        resetSequence.OnComplete(() =>
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene("01. Scene/InGame");
        });
    }
}
