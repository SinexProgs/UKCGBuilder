using System;
using System.Collections;
using System.Collections.Generic;
using SinexProgs.Helpers;
using UnityEngine;

public class ScaleIfOOB : MonoBehaviour
{
    public RectTransform panel;
    public RectTransform parent;
    public bool          ignoreStartScale = true;

    private Vector2 startSize = Vector2.one;

    void OnValidate()
    {
        if (!panel) panel   = (RectTransform)transform;
        if (!parent) parent = (RectTransform)panel.parent;
    }

    void Awake()
    {
        if (!ignoreStartScale)
            startSize = panel.localScale;
    }

    void LateUpdate()
    {
        //panel.localScale = startSize;
        Rect panelRect  = GetWorldRect(panel);
        Rect parentRect = GetWorldRect(parent);
        if (!parentRect.Contains(panelRect))
        {
            float xMinEx = (panelRect.size.x - (parentRect.xMin - panelRect.xMin) * 2f) / panelRect.size.x;
            float yMinEx = (panelRect.size.y - (parentRect.yMin - panelRect.yMin) * 2f) / panelRect.size.y;
            float xMaxEx = (panelRect.size.x - (panelRect.xMax - parentRect.xMax) * 2f) / panelRect.size.x;
            float yMaxEx = (panelRect.size.y - (panelRect.yMax - parentRect.yMax) * 2f) / panelRect.size.y;
            float maxEx  = UsefulFunctions.Min(xMinEx, yMinEx, xMaxEx, yMaxEx);
            panel.localScale *= maxEx;
        }
    }

    Rect GetWorldRect(RectTransform rectTrans)
    {
        Rect rect = rectTrans.rect;
        rect.min = rectTrans.TransformPoint(rect.min);
        rect.max = rectTrans.TransformPoint(rect.max);
        return rect;
    }
}
