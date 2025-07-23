using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ContextMenuCatalog : MonoBehaviour, IPointerEnterHandler
{
    public Button button;
    public List<ContextMenuItemData> itemDatas = new List<ContextMenuItemData>();
    public Vector2 offset;

    private RectTransform rectTransform;

    
    void Awake()
    {
        if (!button) button = GetComponent<Button>();
        rectTransform = (RectTransform)transform;
#if UNITY_WEBGL && !UNITY_EDITOR
        //itemDatas.RemoveAll(x => x.excludeFromWebGL);
        for (int i = itemDatas.Count - 1; i >= 0; i--)
        {
            var curItemData = itemDatas[i];
            if (!curItemData.excludeFromWebGL) continue;
            if (i > 0 && curItemData.includeSeperator)
                itemDatas[i - 1].includeSeperator = true;
            itemDatas.RemoveAt(i);
        }
#endif
        button.onClick.AddListener(ToggleContextMenu);
    }
    void OnDestroy()
    {
        button.onClick.RemoveListener(ToggleContextMenu);
    }

    void ToggleContextMenu()
    {
        ContextMenu.instance.Trigger(this);
    }

    public Vector2 GetMenuPosition()
    {
        return (Vector2)rectTransform.position + offset;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        var contextMenu = ContextMenu.instance;
        if (contextMenu.gameObject.activeSelf)
        {
            contextMenu.Close();
            contextMenu.OpenMenuCatalog(this);
        }
    }
}
