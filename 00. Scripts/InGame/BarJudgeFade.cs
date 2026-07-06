using System.Collections;
using UnityEngine;

public class BarJudge : MonoBehaviour
{
    private const float FadeDurationBeat = 2f;

    public SpriteRenderer[] judgeSprites;
    
    public static BarJudge instance;
    private Coroutine[] fadeCoroutines;
    private bool[] targetVisible;

    private void Awake()
    {
        instance = this;

        int spriteCount = judgeSprites != null ? judgeSprites.Length : 0;
        fadeCoroutines = new Coroutine[spriteCount];
        targetVisible = new bool[spriteCount];

        for (int i = 0; i < spriteCount; i++)
        {
            if (judgeSprites[i] == null) continue;

            judgeSprites[i].sortingOrder = Mathf.Max(judgeSprites[i].sortingOrder, 4);
            judgeSprites[i].color = new Color(1f, 1f, 1f, 0f);
        }
    }


    private IEnumerator CoFadeBarJudge(int index, float targetAlpha)
    {
        float startBeat = NoteManager.instance.currentBeat;
        float startAlpha = judgeSprites[index].color.a;

        while (true)
        {
            float elapsedBeat = NoteManager.instance.currentBeat - startBeat;
            float a = Mathf.Clamp01(elapsedBeat / FadeDurationBeat);
            judgeSprites[index].color = new Color(1f, 1f, 1f, Mathf.Lerp(startAlpha, targetAlpha, a));
            if (a >= 1f) break;

            yield return null;
        }

        judgeSprites[index].color = new Color(1f, 1f, 1f, targetAlpha);
        fadeCoroutines[index] = null;
    }

    public void FadeInBarJudge(int index)
    {
        StartFade(index, true);
    }
    
    public void FadeOutBarJudge(int index)
    {
        StartFade(index, false);
    }

    private void StartFade(int index, bool visible)
    {
        if (judgeSprites == null) return;
        if (index < 0 || index >= judgeSprites.Length || judgeSprites[index] == null) return;
        if (targetVisible[index] == visible && fadeCoroutines[index] != null) return;
        if (targetVisible[index] == visible && Mathf.Approximately(judgeSprites[index].color.a, visible ? 1f : 0f)) return;

        targetVisible[index] = visible;

        if (fadeCoroutines[index] != null)
        {
            StopCoroutine(fadeCoroutines[index]);
        }

        fadeCoroutines[index] = StartCoroutine(CoFadeBarJudge(index, visible ? 1f : 0f));
    }
}
