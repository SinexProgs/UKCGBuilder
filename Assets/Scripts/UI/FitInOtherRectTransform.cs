using System;
using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class FitInOtherRectTransform : MonoBehaviour
{
    public RectTransform fittedRect;
    public bool fitOnHorizontal = true;
    public bool fitOnVertical = true;
    public Vector2 horizontalOffset = Vector2.zero;
    public Vector2 verticalOffset = Vector2.zero;
    
    private RectTransform rectTransform;

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
    }

    private void LateUpdate()
    {
        Transform parent = rectTransform.parent;
        Rect localParentRect = UsefulFunctions.GetLocalRect(fittedRect, parent);
        Rect correctedRect = rectTransform.rect;
        if (fitOnHorizontal)
        {
            correctedRect.xMin = localParentRect.xMin - horizontalOffset.x;
            correctedRect.xMax = localParentRect.xMax + horizontalOffset.y;
        }
        if (fitOnVertical)
        {
            correctedRect.yMin = localParentRect.yMin - verticalOffset.x;
            correctedRect.yMax = localParentRect.yMax + verticalOffset.y;
        }
        
        //rectTransform.anchoredPosition = correctedRect.center;
        //rectTransform.sizeDelta = correctedRect.size;
        rectTransform.offsetMin = correctedRect.min;
        rectTransform.offsetMax = correctedRect.max;
    }
}