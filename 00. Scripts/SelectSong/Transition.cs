using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Transition : MonoBehaviour
{
    public Transform[] transitionObject;

    private void OnEnable()
    {
        foreach (Transform t in transitionObject)
        {
            t.position = new Vector3(0, t.position.y, t.position.z);
        }
        ComeIn();
    }

    public void ComeIn()
    {
        StartCoroutine(ComeInAnimation());
    }
    
    public void TransitionAnimation()
    {
        transitionObject[0].DOMoveX(0f, 0.3f);
        transitionObject[1].DOMoveX(0f, 0.5f);
        transitionObject[2].DOMoveX(0f, 0.7f);
        transitionObject[3].DOMoveX(0f, 1f);
    }

    private IEnumerator ComeInAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        transitionObject[0].DOMoveX(-19.2f, 0.3f);
        transitionObject[1].DOMoveX(-19.2f, 0.5f);
        transitionObject[2].DOMoveX(-19.2f, 0.7f);
        transitionObject[3].DOMoveX(-19.2f, 1f);
    }
}
