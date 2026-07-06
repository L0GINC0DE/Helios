using DG.Tweening;
using UnityEngine;

public class Choose : MonoBehaviour
{
    [SerializeField] private Transform targetTransform;

    public static Choose instance;

    private const float RotateAmount = 120f;

    private readonly int[] index = { 0, 1, 2 };
    public int currentIndex = 0;
    private Tweener rotateTween;

    private void Awake()
    {
        instance = this;
    }

    public void TurnLeft()
    {
        Rotate(RotateAmount, -1);
    }

    public void TurnRight()
    {
        Rotate(-RotateAmount, 1);
    }

    private void Rotate(float amount, int indexDelta)
    {
        if (rotateTween != null && rotateTween.IsActive() && rotateTween.IsPlaying())
            return;

        rotateTween = targetTransform
            .DOLocalRotate(new Vector3(0, 0, amount), 1f, RotateMode.FastBeyond360)
            .SetRelative()
            .SetEase(Ease.OutExpo);

        currentIndex = (currentIndex + indexDelta + index.Length) % index.Length;
    }
}
