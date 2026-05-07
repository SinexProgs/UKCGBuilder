using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI.Extensions;

public class MoveWindowHeader : MonoBehaviour, IDragHandler, IEndDragHandler
{
    public RectTransform window;
    public RectTransform clampArea;
    public bool clampInsideArea;

    private Vector2 deltaClampRemnant;
    
    private void OnValidate()
    {
        window ??= (RectTransform)transform;
        clampArea ??= (RectTransform)window.parent;
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        Vector2 clampedDelta = eventData.delta;
        
        if (clampInsideArea)
        {
            Rect windowRect = UsefulFunctions.GetWorldRect(window);
            Rect clampRect = UsefulFunctions.GetWorldRect(clampArea);
            
            Vector2 minDist = clampRect.min - windowRect.min;
            Vector2 maxDist = clampRect.max - windowRect.max;

            clampedDelta += deltaClampRemnant;
            clampedDelta.x = Mathf.Clamp(clampedDelta.x, minDist.x, maxDist.x);
            clampedDelta.y = Mathf.Clamp(clampedDelta.y, minDist.y, maxDist.y);
            
            deltaClampRemnant += eventData.delta - clampedDelta;
        }
        
        Transform parentTransform = window.parent;
        window.anchoredPosition += (Vector2)parentTransform.InverseTransformVector(clampedDelta);
        
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        deltaClampRemnant = Vector2.zero;
    }
}