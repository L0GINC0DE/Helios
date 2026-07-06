using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

public class GoTutorial : MonoBehaviour
{
    public Transform[] transitionObject;
    
    public void ToTutorial()
    {
        StartCoroutine(Transition());
    }
    private IEnumerator Transition()
    {
        TransitionAnimation();
        yield return new WaitForSeconds(1.5f);
        SceneManager.LoadScene("01. Scene/SSTutorial");
    }
    
    public void TransitionAnimation()
    {
        transitionObject[0].DOMoveX(0f, 0.3f);
        transitionObject[1].DOMoveX(0f, 0.5f);
        transitionObject[2].DOMoveX(0f, 0.7f);
        transitionObject[3].DOMoveX(0f, 1f);
    }
}
