
using UnityEngine;
using UnityEngine.UI;

public class SingleLayoutGroup : HorizontalOrVerticalLayoutGroup
{
    [SerializeField] private RectTransform _layoutChild;

    protected override void Reset()
    {
        base.Reset();
        _layoutChild = (RectTransform)transform.GetChild(0);
    }
    
    public override void CalculateLayoutInputHorizontal()
    {
        rectChildren.Clear();
        rectChildren.Add(_layoutChild);
        m_Tracker.Clear();
        CalcAlongAxis(0, false);
    }
    
    public override void CalculateLayoutInputVertical()
    {
        CalcAlongAxis(1, false);
    }
    
    public override void SetLayoutHorizontal()
    {
        SetChildrenAlongAxis(0, false);
    }

    public override void SetLayoutVertical()
    {
        SetChildrenAlongAxis(1, false);
    }
}