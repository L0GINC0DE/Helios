using DG.Tweening;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartAnimation : MonoBehaviour
{
    [SerializeField] private Volume volume;
    [SerializeField] private float flashIntensity = 12f;
    [SerializeField] private float flashMultiplier = 2f;
    [SerializeField] private float normalIntensity = 1.56f;
    [SerializeField] private float flashFadeDuration = 1.4f;
    [SerializeField] private float duration = 1f;

    private Bloom bloom;
    private Tween bloomTween;

    public Camera camera;
    private Tween cameraTween;


    private float endSize = 5f;

    private void OnEnable()
    {
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }
    
    private void Start()
    {
        KillTweens();

        if (volume == null || !volume.profile.TryGet(out bloom))
            return;

        bloom.intensity.overrideState = true;
        bloom.intensity.value = flashIntensity * flashMultiplier;

        bloomTween = DOTween.To(
                () => bloom.intensity.value,
                value => bloom.intensity.value = value,
                normalIntensity,
                flashFadeDuration
            )
            .SetUpdate(true)
            .SetTarget(this)
            .SetLink(gameObject, LinkBehaviour.KillOnDestroy);

        if (camera != null)
        {
            cameraTween = DOTween.To(
                    () => camera.orthographicSize,
                    value => camera.orthographicSize = value,
                    endSize,
                    duration)
                .SetEase(Ease.OutSine)
                .SetUpdate(true)
                .SetTarget(this)
                .SetLink(gameObject, LinkBehaviour.KillOnDestroy);
        }
    }

    private void OnDisable()
    {
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
        KillTweens();
    }

    private void OnDestroy()
    {
        KillTweens();
    }

    private void OnSceneUnloaded(Scene scene)
    {
        if (scene == gameObject.scene)
            KillTweens();
    }

    private void KillTweens()
    {
        bloomTween?.Kill();
        cameraTween?.Kill();
        DOTween.Kill(this);
        bloomTween = null;
        cameraTween = null;
    }
}
