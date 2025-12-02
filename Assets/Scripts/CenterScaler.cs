using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CenterScaler : MonoBehaviour
{
    [Header("References")]
    public ScrollRect scrollRect;
    public float scaleSpeed = 10f;

    [Header("Scale Settings")]
    public Vector2 normalScale = new Vector2(1.11f, 1f);
    public Vector2 maxScale = new Vector2(4.66f, 1.8f);
    public float maxDistance = 240f;
    public float centerZoneWidth = 80f;

    private readonly List<RectTransform> items = new List<RectTransform>();
    private bool initialized = false;

    void Start()
    {
        if (scrollRect == null)
        {
            Debug.LogError("?? ScrollRect ch?a ???c gán vào CenterScaler!");
            return;
        }

        items.Clear();
        foreach (Transform child in scrollRect.content)
        {
            if (child is RectTransform rt)
                items.Add(rt);
        }
    }

    void Update()
    {
        // Ch? 1 frame ?? ScrollSnapPixelPerfect c?n gi?a xong
        if (!initialized)
        {
            initialized = true;
            return;
        }

        if (scrollRect == null || scrollRect.viewport == null) return;
        UpdateItemScales();
    }

    void UpdateItemScales()
    {
        RectTransform viewport = scrollRect.viewport;
        Vector3 viewportCenter = viewport.TransformPoint(new Vector3(viewport.rect.width / 2f, 0f, 0f));

        foreach (RectTransform item in items)
        {
            float distance = Mathf.Abs(item.position.x - viewportCenter.x);
            Vector3 targetScale;

            if (distance <= centerZoneWidth / 2f)
            {
                targetScale = new Vector3(maxScale.x, maxScale.y, 1f);
            }
            else if (distance <= maxDistance)
            {
                float t = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(centerZoneWidth / 2f, maxDistance, distance));
                float scaleX = Mathf.Lerp(maxScale.x, normalScale.x, t);
                float scaleY = Mathf.Lerp(maxScale.y, normalScale.y, t);
                targetScale = new Vector3(scaleX, scaleY, 1f);
            }
            else
            {
                targetScale = new Vector3(normalScale.x, normalScale.y, 1f);
            }

            item.localScale = Vector3.Lerp(item.localScale, targetScale, Time.deltaTime * scaleSpeed);
        }
    }

    void OnDrawGizmos()
    {
        if (scrollRect == null || scrollRect.viewport == null) return;

        RectTransform vp = scrollRect.viewport;
        Vector3 center = vp.TransformPoint(new Vector3(vp.rect.width / 2f, 0f, 0f));

        Gizmos.color = new Color(1f, 1f, 0f, 0.25f);
        Gizmos.DrawCube(center, new Vector3(centerZoneWidth, vp.rect.height, 0.1f));
    }
}
