using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ToOffset : MonoBehaviour
{
    public GameObject transitionObject;

    public void OnClick()
    {
        StartCoroutine(ToOffsetControl());
    }

    public IEnumerator ToOffsetControl()
    {
        yield return transitionObject.transform.DOScale(new Vector3(30f, 30f, 0f), 1.5f).WaitForCompletion();
        SceneManager.LoadScene("01. Scene/OfffsetControl");
    }
}
