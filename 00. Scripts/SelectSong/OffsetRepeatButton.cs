using UnityEngine;
using UnityEngine.EventSystems;

public class OffsetRepeatButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
{
    [SerializeField] private offsetText target;
    [SerializeField] private bool increase = true;
    [SerializeField] private float initialDelay = 0.35f;
    [SerializeField] private float repeatInterval = 0.05f;

    private bool isHolding;
    private float nextRepeatTime;

    private void Update()
    {
        if (!isHolding || target == null) return;

        float currentTime = Time.unscaledTime;
        if (currentTime < nextRepeatTime) return;

        ApplyOffset();
        nextRepeatTime = currentTime + repeatInterval;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isHolding = true;
        nextRepeatTime = Time.unscaledTime + initialDelay;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHolding = false;
    }

    private void OnDisable()
    {
        isHolding = false;
    }

    private void ApplyOffset()
    {
        if (increase)
            target.IncreaseOffset();
        else
            target.DecreaseOffset();
    }
}
