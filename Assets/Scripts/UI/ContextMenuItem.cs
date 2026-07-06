using SinexProgs.Helpers.Color;
using System.Collections;
using System.Collections.Generic;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;

public class ContextMenuItem : MonoBehaviour
{
    public RectTransform rectTransform;
    public GameObject seperator;
    public Text label;
    public Image icon;
    public Text hotkey;
    public Button button;
    public GameObject checkmark;
    public float seperatorMult = 1.125f;
    public float noInterBrightness = 0.5f;

    private ContextMenuItemData itemData;
    private int itemOrder;
    private float startHeight = 26;

    private Color startTextColor = Color.white;
    private Color noInterTextColor = Color.gray;
    private Color headerTextColor = Color.black;

    void Start()
    {
        if (!rectTransform) rectTransform = (RectTransform)transform;
        //startHeight = rectTransform.sizeDelta.y;
        if (!label) label = GetComponentInChildren<Text>();
        //startTextColor = label.color;
        noInterTextColor = ColorHelpers.AdjustBrightness(startTextColor, noInterBrightness, false);
        headerTextColor = startTextColor.Inverted();
        if (!button) button = GetComponentInChildren<Button>();
        button.onClick.AddListener(Execute);
    }

    void OnDestroy()
    {
        button.onClick.RemoveListener(Execute);
    }

    void Execute()
    {
        itemData.func.Invoke();
        if (itemData.closeMenuOnClick)
            ContextMenu.instance.Close();
    }

    public void Assign(ContextMenuItemData itemData, int order)
    {
        this.itemData = itemData;
        itemOrder = order;
        label.text = itemData.name;
        icon.gameObject.SetActive(itemData.icon);
        icon.sprite = itemData.icon;
        icon.rectTransform.sizeDelta = Vector2.one * itemData.iconSize;
        Binding binding = itemData.hotkey.GetBinding();
        hotkey.text = binding != null ? binding.GetCombinationString() : string.Empty;
        seperator.SetActive(itemData.includeSeperator);
        UpdateInteractable();
        UpdateChecked();
        button.enabled = !itemData.header;
        Vector2 size = rectTransform.sizeDelta;
        if (itemData.includeSeperator)
            size.y = startHeight * seperatorMult;
        else
            size.y = startHeight;
        rectTransform.sizeDelta = size;
    }

    public void UpdateInteractable()
    {
        bool interactable = true;
        if (itemData.getInteractable.target != null && !itemData.header)
            interactable = itemData.getInteractable.Invoke() ^ itemData.invertInteractable;
        else
            interactable = itemData.fallbackInteractable;

        Color color = itemData.header ? headerTextColor : (interactable ? startTextColor : noInterTextColor);
        label.color = color;
        icon.color = color;
        button.interactable = interactable;
    }
    public void UpdateChecked()
    {
        bool check = false;
        if (itemData.getChecked.target != null) check = itemData.getChecked.Invoke();
        checkmark.SetActive(check);
    }

    public void UpdateInteractableAndChecked()
    {
        UpdateInteractable();
        UpdateChecked();
    }
}
