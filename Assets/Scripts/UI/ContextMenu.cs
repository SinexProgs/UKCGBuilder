using System;
using System.Collections;
using System.Collections.Generic;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class ContextMenu : MonoBehaviour, IPointerExitHandler, IPointerEnterHandler
{
    public ContextMenuItem itemTemplate;
    public Transform menuItemsParent;
    public CanvasGroup canvasGroup;

    private RectTransform rectTransform;
    private ContextMenuCatalog prevMenuCatalog;

    private List<ContextMenuItem> menuItems = new List<ContextMenuItem>();
    //private List<GameObject> seperators = new List<GameObject>();
    private bool hovered;

    public static ContextMenu instance;

    void Awake()
    {
        instance = this;
        rectTransform = (RectTransform)transform;
        gameObject.SetActive(false);
    }

    void Update()
    {
        if (Input.GetMouseButtonUp(0) && !hovered) Close();
        canvasGroup.alpha += 10f * Time.deltaTime;
    }

    void LateUpdate()
    {
        if (prevMenuCatalog)
        {
            int count = prevMenuCatalog.itemDatas.Count;
            menuItems[Time.frameCount % count].UpdateInteractableAndChecked();
        }
    }

    void OnDisable()
    {
        canvasGroup.alpha = 0f;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
    public void Open()
    {
        gameObject.SetActive(true);
    }

    public void Trigger(ContextMenuCatalog menuCatalog)
    {
        if (prevMenuCatalog && menuCatalog == prevMenuCatalog && gameObject.activeSelf)
            Close();
        else
            OpenMenuCatalog(menuCatalog);
    }

    public void OpenMenuCatalog(ContextMenuCatalog menuCatalog)
    {
        rectTransform.position = menuCatalog.GetMenuPosition();
        
        if (prevMenuCatalog != menuCatalog)
            GenerateMenu(menuCatalog);
        else
            UpdateAllItems(menuCatalog);
        
        Open();
        prevMenuCatalog = menuCatalog;
    }

    void GenerateMenu(ContextMenuCatalog menuCatalog)
    {
        List<ContextMenuItemData> itemDatas = menuCatalog.itemDatas;
        if (itemDatas.Count > menuItems.Count)
        {
            int needMore = itemDatas.Count - menuItems.Count;
            int initCount = menuItems.Count;
            for (int i = 0; i < needMore; i++)
            {
                ContextMenuItem item = Instantiate(itemTemplate, menuItemsParent);
                item.gameObject.SetActive(true);
                item.gameObject.name = $"Item {(initCount + i).ToString()}";
                menuItems.Add(item);
            }
        }
        else if (itemDatas.Count < menuItems.Count)
        {
            int needLess = menuItems.Count - itemDatas.Count;
            for (int i = 0; i < needLess; i++)
            {
                int index = menuItems.Count - 1 - i;
                menuItems[index].gameObject.SetActive(false);
            }
        }
        for (int i = 0; i < itemDatas.Count; i++)
        {
            ContextMenuItem item = menuItems[i];
            item.gameObject.SetActive(true);
            item.Assign(itemDatas[i], i);
        }
    }

    void UpdateAllItems(ContextMenuCatalog menuCatalog)
    {
        for (int i = 0; i < menuCatalog.itemDatas.Count; i++)
        {
            menuItems[i].UpdateInteractableAndChecked();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        hovered = true;
    }
}

[Serializable]
public class ContextMenuItemData
{
    public string name;
    public Sprite icon;
    public float iconSize = 16f;
    public Hotkey hotkey;
    public bool header;
    public GetInteractable getInteractable = new GetInteractable();
    public bool invertInteractable = false;
    public bool fallbackInteractable = true;
    public GetChecked getChecked = new GetChecked();
    public bool invertChecked = false;
    public UnityEvent func;
    public bool closeMenuOnClick = true;
    public bool includeSeperator;
    public bool excludeFromWebGL;
}

[Serializable]
public class GetInteractable : SerializableCallback<bool> { }
[Serializable]
public class GetChecked : SerializableCallback<bool> { }