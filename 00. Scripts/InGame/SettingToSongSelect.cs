using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingToSongSelect : MonoBehaviour
{
    public GameObject settingLeave;
    public GameObject transition;
    [SerializeField] private string targetScene = "01. Scene/SongSelect";
    [SerializeField] private bool resumeTutorial;
    [SerializeField] private int tutorialResumePage = 23;

    private Sequence leaveSequence;
    private bool isLeaving;

    public void OnClick()
    {
        if (isLeaving)
            return;

        isLeaving = true;
        leaveSequence?.Kill();

        leaveSequence = DOTween.Sequence().SetUpdate(true);

        if (settingLeave != null)
        {
            leaveSequence.Append(settingLeave.transform
                .DOMove(new Vector3(11f, 2f, 0f), 0.7f)
                .SetEase(Ease.OutExpo));
            leaveSequence.Append(settingLeave.transform
                .DOMove(new Vector3(-10f, -2.3f, 0f), 0.5f)
                .SetEase(Ease.InExpo));
        }

        if (transition != null)
        {
            leaveSequence.Append(transition.transform
                .DOScaleY(20f, 0.3f)
                .SetEase(Ease.InExpo));
        }

        leaveSequence.OnComplete(() =>
        {
            Time.timeScale = 1f;
            if (resumeTutorial)
            {
                PlayerPrefs.SetInt(TutorialPresenter.ResumePagePrefsKey, tutorialResumePage);
                PlayerPrefs.Save();
            }

            SceneManager.LoadScene(targetScene);
        });
    }

    private void OnDestroy()
    {
        leaveSequence?.Kill();
    }
}
