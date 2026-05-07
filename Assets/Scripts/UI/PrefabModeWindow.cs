using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PrefabModeWindow : MonoBehaviour
{
    public Dropdown prefabDD;
    //public CellPrefab value { get; private set; }

    public static PrefabModeWindow instance;

    void Awake()
    {
        instance = this;

        prefabDD.onValueChanged.AddListener(x =>
            SettingsManager.values.selectedPrefab = StaticEditorFunctions.GetPrefabFromNum(x));
    }

    void Start()
    {
        ViewportUI.instance.onModeChanged += ActivateIfPrefabMode;
        ActivateIfPrefabMode(default);
    }

    void OnEnable()
    {
        prefabDD.value = SettingsManager.values.selectedPrefab.GetPrefabOrderNumber();
    }

    void ActivateIfPrefabMode(EditorMode prevMode)
    {
        bool prefabMode = SettingsManager.values.editorMode == EditorMode.Prefab;
        gameObject.SetActive(prefabMode);
    }
    
    void Update()
    {
        if (Hotkeys.CopyPrefabToCurrent.IsDown() && ColumnData.HoveredColumn)
        {
            prefabDD.value = ColumnData.HoveredColumn.cellData.prefab.GetPrefabOrderNumber();
            SettingsManager.values.selectedPrefab = ColumnData.HoveredColumn.cellData.prefab;
        }
    }
}
