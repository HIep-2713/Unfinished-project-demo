using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class ScrollSnapPixelPerfect : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    [Header("References")]
    public ScrollRect scrollRect;
    public RectTransform content;
    public List<RectTransform> items;

    [Header("Snap Settings")]
    public float snapSpeed = 10f;
    public float flickThreshold = 50f; // Pixel per second
    public int maxFlickJump = 2;

    private bool isDragging = false;
    private bool isSnapping = false;
    private Vector2 dragStartPos;
    private float dragStartTime;
    private int targetIndex = 0;
    private Vector2 targetPosition;

    void Awake()
    {
        // C?n gi?a item m?c ??nh ngay t? khi load (Awake ch?y tr??c Start)
        if (items != null && items.Count > 0)
        {
            targetIndex = items.Count / 2; // ch?n item gi?a làm m?c ??nh
            targetPosition = GetSnapPosition(targetIndex);
            content.anchoredPosition = targetPosition;
            isSnapping = false;
        }
    }

    void Update()
    {
        // Ch? th?c hi?n Snap khi ng??i dùng không còn kéo và ?ang trong tr?ng thái snapping
        if (isSnapping && !isDragging)
        {
            content.anchoredPosition = Vector2.Lerp(content.anchoredPosition, targetPosition, Time.deltaTime * snapSpeed);

            if (Vector2.Distance(content.anchoredPosition, targetPosition) < 0.1f)
            {
                content.anchoredPosition = targetPosition;
                isSnapping = false;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        isSnapping = false;
        dragStartPos = eventData.position;
        dragStartTime = Time.time;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        float dragDistance = eventData.position.x - dragStartPos.x;
        float dragDuration = Time.time - dragStartTime;
        float dragSpeed = dragDistance / dragDuration;

        int direction = dragSpeed > 0 ? -1 : 1;
        int flickStep = 0;

        if (Mathf.Abs(dragSpeed) > flickThreshold)
        {
            flickStep = Mathf.Clamp(Mathf.RoundToInt(Mathf.Abs(dragSpeed) / flickThreshold), 1, maxFlickJump);
        }

        targetIndex = GetClosestItemIndex();
        targetIndex += direction * flickStep;
        targetIndex = Mathf.Clamp(targetIndex, 0, items.Count - 1);

        targetPosition = GetSnapPosition(targetIndex);
        isSnapping = true;
    }

    private int GetClosestItemIndex()
    {
        float minDist = float.MaxValue;
        int closestIndex = 0;

        for (int i = 0; i < items.Count; i++)
        {
            float dist = Vector2.Distance(content.anchoredPosition, GetSnapPosition(i));
            if (dist < minDist)
            {
                minDist = dist;
                closestIndex = i;
            }
        }
        return closestIndex;
    }

    private Vector2 GetSnapPosition(int index)
    {
        return new Vector2(-items[index].anchoredPosition.x, content.anchoredPosition.y);
    }
}
