using TMPro;
using UnityEngine;

public class offsetText : MonoBehaviour
{
    private const string OffsetKey = "offset";

    public TextMeshProUGUI offsetTextMesh;
    [SerializeField] private float stepMilliseconds = 1f;
    [SerializeField] private float minMilliseconds = -1000f;
    [SerializeField] private float maxMilliseconds = 1000f;

    private void Awake()
    {
        RefreshText();
    }

    private void OnEnable()
    {
        RefreshText();
    }

    public void IncreaseOffset()
    {
        AdjustOffset(stepMilliseconds);
    }

    public void DecreaseOffset()
    {
        AdjustOffset(-stepMilliseconds);
    }

    public void AdjustOffset(float deltaMilliseconds)
    {
        SetOffset(GetOffsetMilliseconds() + deltaMilliseconds);
    }

    public void SetOffset(float offsetMilliseconds)
    {
        float clampedMilliseconds = Mathf.Clamp(offsetMilliseconds, minMilliseconds, maxMilliseconds);
        PlayerPrefs.SetFloat(OffsetKey, clampedMilliseconds / 1000f);
        PlayerPrefs.Save();
        RefreshText();
    }

    private float GetOffsetMilliseconds()
    {
        return PlayerPrefs.GetFloat(OffsetKey, 0f) * 1000f;
    }

    private void RefreshText()
    {
        if (offsetTextMesh == null) return;
        offsetTextMesh.text = $"{GetOffsetMilliseconds().ToString("F0")}ms";
    }
}
