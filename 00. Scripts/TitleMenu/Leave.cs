using DG.Tweening;
using UnityEngine;

public class Leave : MonoBehaviour
{
    public Transform leaveUI;
    public void GameLeave()
    {
        Application.Quit();
    }
    public void Pick()
    {
        leaveUI.DOLocalMoveX(-400, 0.3f).SetEase(Ease.OutCubic);
    }
    public void NoPick()
    {
        leaveUI.DOLocalMoveX(-431.9f, 0.3f).SetEase(Ease.OutCubic);
    }
}
