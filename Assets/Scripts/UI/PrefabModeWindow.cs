using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PrefabModeWindow : MonoBehaviour
{
    public Dropdown prefabDD;
    public CellPrefab value { get; private set; }

    public static PrefabModeWindow instance;

    void Awake()
    {
        instance = this;

        value = CellPrefab.None;
        prefabDD.onValueChanged.AddListener(x => value = StaticEditorFunctions.GetPrefabFromNum(x));
    }

    void Start()
    {
        ViewportUI.instance.onModeChanged += ActivateIfPrefabMode;
        ActivateIfPrefabMode(default);
    }

    void ActivateIfPrefabMode(EditorMode prevMode)
    {
        bool prefabMode = SettingsManager.values.editorMode == EditorMode.Prefab;
        gameObject.SetActive(prefabMode);
    }
    
    /*void Update()
    {
        if (SettingsManager.values.editorMode == EditorMode.Prefab)
        {
            gameObject.SetActive(true);
            if (Hotkeys.CopyPrefabToCurrent && ColumnData.HoveredColumn)
            {
                prefabDD.value = ColumnData.HoveredColumn.cellData.prefab.GetPrefabOrderNumber();
                value = ColumnData.HoveredColumn.cellData.prefab;
            }
        }
        else
            gameObject.SetActive(false);
    }*/

    void Update()
    {
        if (Hotkeys.CopyPrefabToCurrent.IsDown() && ColumnData.HoveredColumn)
        {
            prefabDD.value = ColumnData.HoveredColumn.cellData.prefab.GetPrefabOrderNumber();
            value = ColumnData.HoveredColumn.cellData.prefab;
        }
    }
}
