using UnityEngine;

public class TailSizer : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Size(float worldLength)
    {
        float safeWorldLength = Mathf.Max(0f, worldLength);
        float parentXScale = transform.parent != null ? Mathf.Abs(transform.parent.lossyScale.x) : 1f;
        if (parentXScale <= Mathf.Epsilon) parentXScale = 1f;

        float localLength = safeWorldLength / parentXScale;
        float spriteLength = 1f;

        if (spriteRenderer != null && spriteRenderer.sprite != null)
        {
            spriteLength = spriteRenderer.sprite.bounds.size.x;
        }

        transform.localScale = new Vector3(localLength / spriteLength, 1, 1);
        transform.localPosition = new Vector3(-(localLength / 2f), 0, 0);
    }
}
