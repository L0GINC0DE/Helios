using DG.Tweening;
using UnityEngine;

public class Credit : MonoBehaviour
{
    public bool CreditOn;
    public GameObject creditPanel;
    public Transform creditUI;
    public void YTButton()
    {
        Application.OpenURL("https://www.youtube.com/watch?v=yH88qRmgkGI&list=PLR0gMmmNSx-8");
    }

    public void ShowCredit()
    {
        creditPanel.transform.DOMoveX( CreditOn == true ? 7.5f : 13.5f, 0.5f).SetEase(ease:Ease.OutQuint);
        if (CreditOn) CreditOn = false;
        else CreditOn = true;
    }
    public void Pick()
    {
        creditUI.DOLocalMoveX(-470, 0.3f).SetEase(Ease.OutCubic);
    }
    public void NoPick()
    {
        creditUI.DOLocalMoveX(-497.1f, 0.3f).SetEase(Ease.OutCubic);
    }
}
