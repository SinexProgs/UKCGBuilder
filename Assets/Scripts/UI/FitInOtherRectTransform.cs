using System;
using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

[DefaultExecutionOrder(67)]
public class FitInOtherRectTransform : MonoBehaviour
{
    public RectTransform fittedRect;
    [Space]
    public bool fitOnHorizontal = true;
    public bool fitOnVertical = true;
    public Vector2 horizontalOffset = Vector2.zero;
    public Vector2 verticalOffset = Vector2.zero;
    [Space] 
    public bool matchRotation;
    [Space]
    public bool matchHorizontalScale = true;
    public bool matchVerticalScale = true;
    [Space]
    public bool matchActivity = true;

    private RectTransform rectTransform
    {
        get
        {
            if (!rectTransformField) 
                rectTransformField = (RectTransform)transform;
            return rectTransformField;
        }
    }
    private RectTransform rectTransformField;
    private ActivationChangeNotifier activeNotifier;
    
    private void Awake()
    {
        //print($"START {rectTransform.offsetMin} : {rectTransform.offsetMax}");
        if (matchActivity)
        {
            activeNotifier = fittedRect.gameObject.GetComponent<ActivationChangeNotifier>() ??
                             fittedRect.gameObject.AddComponent<ActivationChangeNotifier>();
            activeNotifier.OnChange += OnActiveChanged;
        }
    }

    private void OnActiveChanged(bool active)
    {
        if (matchActivity)
            gameObject.SetActive(active);
    }

    private void LateUpdate()
    {
        Fit();
    }

    public void Fit()
    {
        var parent = (RectTransform)rectTransform.parent;
        Rect localParentRect = UsefulFunctions.GetLocalRectScaleless(fittedRect, parent);
        Rect correctedRect = UsefulFunctions.GetLocalRectScaleless(rectTransform, parent);
        //print($"SR {correctedRect.min} : {correctedRect.max}");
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

        Rect parentRect = parent.rect;
        //print($"PR {parentRect.min} : {parentRect.max}");
        
        Vector2 anchoredMin = UsefulFunctions.LerpUnclamped(parentRect.min, parentRect.max, rectTransform.anchorMin);
        Vector2 anchoredMax = UsefulFunctions.LerpUnclamped(parentRect.min, parentRect.max, rectTransform.anchorMax);
        
        //rectTransform.anchoredPosition = correctedRect.center;
        //rectTransform.sizeDelta = correctedRect.size;
        rectTransform.offsetMin = correctedRect.min - anchoredMin;
        rectTransform.offsetMax = correctedRect.max - anchoredMax;

        Vector3 fittedPosition = fittedRect.position;
        if (matchRotation)
        {
            Quaternion fittedRotation = fittedRect.rotation;
            Vector3 offset = rectTransform.position - fittedPosition;
            Vector3 rotatedOffset = fittedRotation * offset;
            
            rectTransform.position = fittedPosition + rotatedOffset;
            rectTransform.rotation = fittedRotation;
        }
        if (matchHorizontalScale || matchVerticalScale)
        {
            Vector2 scaleInParentSpace = parent.InverseTransformVector(fittedRect.lossyScale);
            Vector2 localScale = rectTransform.localScale;
            
            if (matchHorizontalScale) localScale.x = scaleInParentSpace.x;
            if (matchVerticalScale) localScale.y = scaleInParentSpace.y;
            
            Vector2 curPos = rectTransform.localPosition;
            Vector2 fitPos = parent.InverseTransformPoint(fittedPosition);
            Vector2 pivotedPos = UsefulFunctions.LerpUnclamped(fitPos, curPos, localScale);
            
            rectTransform.localPosition = pivotedPos;
            rectTransform.localScale = localScale;
        }
        //print($"{correctedRect.min - anchoredMin} : {correctedRect.max - anchoredMax}");
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(FitInOtherRectTransform))]
[CanEditMultipleObjects]
public class FitInOtherRectTransformEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();
        if (GUILayout.Button("Fit"))
        {
            foreach (Object obj in targets)
            {
                var fittedRect = (FitInOtherRectTransform)obj;
                Undo.RecordObject((RectTransform)fittedRect.transform, "Fit RectTransform");
                fittedRect.Fit();
                if (fittedRect.matchActivity)
                    fittedRect.gameObject.SetActive(fittedRect.fittedRect.gameObject.activeSelf);
            }
        }
    }
}
#endif