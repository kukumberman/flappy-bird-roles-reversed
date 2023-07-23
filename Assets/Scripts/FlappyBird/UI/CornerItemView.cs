using System;
using UnityEngine;

public sealed class CornerItemView : MonoBehaviour
{
    [SerializeField]
    private Vector2Int _paddingDirection;

    [SerializeField]
    private RectTransform _horizontal;

    [SerializeField]
    private RectTransform _vertical;

    public void SetSize(int padding, int boxSize, int thickness)
    {
        var rt = transform as RectTransform;
        rt.anchoredPosition = _paddingDirection * padding;
        rt.sizeDelta = Vector2.one * boxSize;

        SetWidth(_horizontal, thickness);
        SetWidth(_vertical, thickness);
    }

    private void SetWidth(RectTransform element, int thickness)
    {
        var size = element.sizeDelta;
        size.x = Math.Sign(size.x) * thickness;
        size.y = Math.Sign(size.y) * thickness;
        element.sizeDelta = size;
    }
}
