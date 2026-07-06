using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using Image = UnityEngine.UI.Image;

public class ToTitle : MonoBehaviour
{
    public Image toTitle;
    public GameObject gameObject;

    public void OnClick()
    {
        StartCoroutine(ToTitleAnimation());
    }

    public IEnumerator ToTitleAnimation()
    {
        gameObject.SetActive(true);
        yield return toTitle.DOFade(1f, 1f).WaitForCompletion();
        SceneManager.LoadScene("01. Scene/TitleMenu");
    }
}
