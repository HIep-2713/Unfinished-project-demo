using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public class ShopScroll : MonoBehaviour
{
    public ScrollRect scrollRect;
    public RectTransform content;
    public RectTransform centerPoint;
    public float scaleUp = 1.2f;
    public float scaleSpeed = 10f;
    public float spacing = 300f;

    private List<RectTransform> items = new List<RectTransform>();
    private int itemCount;

    void Start()
    {
        foreach (Transform child in content)
            items.Add(child.GetComponent<RectTransform>());

        itemCount = items.Count;
    }

    void Update()
    {
        InfiniteScroll();
        ScaleCenterItem();
    }

    void InfiniteScroll()
    {
        for (int i = 0; i < itemCount; i++)
        {
            float distance = items[i].anchoredPosition.x - content.anchoredPosition.x;
            if (distance < -spacing * 2)
            {
                Vector2 newPos = items[i].anchoredPosition;
                newPos.x += spacing * itemCount;
                items[i].anchoredPosition = newPos;
            }
            else if (distance > spacing * itemCount)
            {
                Vector2 newPos = items[i].anchoredPosition;
                newPos.x -= spacing * itemCount;
                items[i].anchoredPosition = newPos;
            }
        }
    }

    void ScaleCenterItem()
    {
        float nearestDistance = float.MaxValue;
        RectTransform nearestItem = null;

        foreach (var item in items)
        {
            float distance = Mathf.Abs(centerPoint.position.x - item.position.x);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearestItem = item;
            }
        }

        foreach (var item in items)
        {
            float targetScale = (item == nearestItem) ? scaleUp : 1f;
            item.localScale = Vector3.Lerp(item.localScale, Vector3.one * targetScale, Time.deltaTime * scaleSpeed);
        }
    }
}
