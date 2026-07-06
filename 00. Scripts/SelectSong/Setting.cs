using DG.Tweening;
using UnityEngine;

public class Setting : MonoBehaviour
{
    [Header("SettingButton")]
    public GameObject SettingButton;
    public GameObject[] settingParts;
    public GameObject settingUI;

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.5f;

    [Header("Tutorial")]
    [SerializeField] private TutorialPresenter tutorialPresenter;
    [SerializeField] private int tutorialAdvancePage = 4;

    private bool isOpen = false;
    private Sequence settingSequence;
    private CanvasGroup settingCanvasGroup;

    private void Start()
    {
        if (SettingButton != null)
            SettingButton.SetActive(true);

        PrepareSettingCanvasGroup();
        SetSettingPartsActive(false);

        if (settingUI != null)
            settingUI.SetActive(false);
    }

    public void EnableSettings()
    {
        if (isOpen)
            return;

        isOpen = true;
        tutorialPresenter?.AdvanceFromRequiredAction(tutorialAdvancePage);
        PlaySettingsAnimation(true);
    }

    public void DisableSettings()
    {
        if (!isOpen)
            return;

        isOpen = false;
        PlaySettingsAnimation(false);
    }

    public void ToggleSettings(bool toggle)
    {
        ToggleSettings();
    }

    public void ToggleSettings()
    {
        if (isOpen)
            DisableSettings();
        else
            EnableSettings();
    }

    private void PlaySettingsAnimation(bool open)
    {
        settingSequence?.Kill();
        PrepareSettingCanvasGroup();

        if (SettingButton != null && open)
            SettingButton.SetActive(false);

        SetSettingPartsActive(true);

        if (settingUI != null)
            settingUI.SetActive(true);

        if (settingCanvasGroup != null)
        {
            settingCanvasGroup.alpha = open ? 0f : 1f;
            settingCanvasGroup.blocksRaycasts = open;
            settingCanvasGroup.interactable = open;
        }

        settingSequence = DOTween.Sequence();
        if (settingParts.Length > 1 && settingParts[1] != null)
            settingSequence.Join(settingParts[1].transform.DOLocalMoveX(open ? 202.5f : 600f, animationDuration));

        if (settingParts.Length > 2 && settingParts[2] != null)
            settingSequence.Join(settingParts[2].transform.DOLocalMove(open ? new Vector3(202.5f, -10f, 0) : new Vector3(600f, 297.4f, 0), animationDuration));

        if (settingParts.Length > 3 && settingParts[3] != null)
            settingSequence.Join(settingParts[3].transform.DOLocalMoveY(open ? -10f : 297.4f, animationDuration));

        if (settingCanvasGroup != null && open)
            settingSequence.Append(settingCanvasGroup.DOFade(1f, animationDuration));

        if (!open)
        {
            if (settingUI != null)
                settingUI.SetActive(false);

            settingSequence.OnComplete(() =>
            {
                SetSettingPartsActive(false);

                if (SettingButton != null)
                    SettingButton.SetActive(true);
            });
        }
    }

    private void PrepareSettingCanvasGroup()
    {
        if (settingCanvasGroup != null)
            return;

        if (settingUI == null)
            return;

        settingCanvasGroup = settingUI.GetComponent<CanvasGroup>();
        if (settingCanvasGroup == null)
            settingCanvasGroup = settingUI.AddComponent<CanvasGroup>();
    }

    private void SetSettingPartsActive(bool active)
    {
        for (int i = 0; i < settingParts.Length; i++)
        {
            if (settingParts[i] != null)
                settingParts[i].SetActive(active);
        }
    }
}
