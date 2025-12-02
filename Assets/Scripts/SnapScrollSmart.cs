using UnityEngine;
using UnityEngine.UI;

public class SnapScrollSmart : MonoBehaviour
{
    [Header("References")]
    public ScrollRect scrollRect;

    [Header("Settings")]
    public int totalItems = 11;           // Tổng số skin
    public float snapSpeed = 10f;         // Tốc độ mượt khi snap
    public float strongSwipeThreshold = 800f; // Ngưỡng vận tốc vuốt mạnh
    public int strongSwipeStep = 4;       // Vuốt mạnh: nhảy 4 skin

    private bool isDragging = false;
    private float[] snapPoints;           // Các vị trí snap (value)
    private float targetValue;
    private int currentIndex = 0;

    void Start()
    {
        if (scrollRect == null)
        {
            Debug.LogError("Chưa gán ScrollRect!");
            return;
        }

        // Tạo các snap point (giá trị 0 → 1)
        snapPoints = new float[totalItems];
        float step = 1f / (totalItems - 1);
        for (int i = 0; i < totalItems; i++)
            snapPoints[i] = i * step;

        targetValue = scrollRect.horizontalNormalizedPosition;
    }

    void Update()
    {
        if (!isDragging)
        {
            scrollRect.horizontalNormalizedPosition = Mathf.Lerp(
                scrollRect.horizontalNormalizedPosition,
                targetValue,
                Time.deltaTime * snapSpeed
            );
        }
    }

    public void OnBeginDrag()
    {
        isDragging = true;
    }

    public void OnEndDrag()
    {
        isDragging = false;

        float velocity = scrollRect.velocity.x;

        // Xác định hướng
        int direction = velocity > 0 ? -1 : 1;

        // Tìm index gần nhất hiện tại
        int nearest = FindNearestIndex(scrollRect.horizontalNormalizedPosition);

        // Tính bước nhảy
        int step = 1;
        if (Mathf.Abs(velocity) > strongSwipeThreshold)
            step = strongSwipeStep;

        // Tính index mới
        int newIndex = Mathf.Clamp(nearest + direction * step, 0, totalItems - 1);

        currentIndex = newIndex;
        targetValue = snapPoints[newIndex];
    }

    private int FindNearestIndex(float value)
    {
        int nearest = 0;
        float minDistance = Mathf.Abs(value - snapPoints[0]);
        for (int i = 1; i < snapPoints.Length; i++)
        {
            float distance = Mathf.Abs(value - snapPoints[i]);
            if (distance < minDistance)
            {
                nearest = i;
                minDistance = distance;
            }
        }
        return nearest;
    }
}
