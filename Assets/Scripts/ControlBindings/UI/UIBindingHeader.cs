using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIBindingHeader : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    public Text text;
    public Button expandButton;
    public RectTransform expandIcon;
    public Color textNormalColor = Color.white;
    public Color textHoverColor = Color.gray;

    private UIBindingGroup _bindingGroup;
    
    public void SetGroup(UIBindingGroup group)
    {
        _bindingGroup = group;
        expandButton.onClick.AddListener(() => { group.Toggle(); UpdateIcon(); });
    }

    private void UpdateIcon()
    {
        expandIcon.localEulerAngles = new Vector3(0f, 0f, _bindingGroup.opened ? 180f : 0f);
    }
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        //text.color = textHoverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        //text.color = textNormalColor;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        //_bindingGroup.Toggle();
        //UpdateIcon();
    }
}