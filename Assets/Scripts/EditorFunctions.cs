using System;
using System.Collections;
using System.Collections.Generic;
using SinexProgs.Helpers;
using UnityEngine;

public class EditorFunctions : MonoBehaviour
{
    public static EditorFunctions instance;

    void Awake()
    {
        instance = this;
    }

    public bool CheckSelectionDragMode(int modeNum)
    {
        return (int)SettingsManager.values.selectionDrag == modeNum;
    }
    public bool CheckSelectionDragMode(SelectionDrag modeNum)
    {
        return SettingsManager.values.selectionDrag == modeNum;
    }

    public void SetSelectionDragMode(int mode)
    {
        SettingsManager.values.selectionDrag = (SelectionDrag)mode;
    }
    public void SetSelectionDragMode(SelectionDrag mode)
    {
        SettingsManager.values.selectionDrag = mode;
    }

    public bool CheckPrefabFilterBit(int bitNum)
    {
        return UsefulFunctions.GetBit((int)SettingsManager.values.prefabFilterFlag, bitNum);
    }
    public void TogglePrefabFilterBit(int bitNum)
    {
        SettingsManager.values.prefabFilterFlag = (PrefabFilterFlag)UsefulFunctions.FlipBit((int)SettingsManager.values.prefabFilterFlag, bitNum);
    }

    public bool IsUndoHistoryEmpty()
    {
        return UndoSystem.undoHistory.IsEmpty;
    }
    public bool IsRedoHistoryEmpty()
    {
        return UndoSystem.redoHistory.IsEmpty;
    }
    public bool IsUndoAvailable()
    {
        return !IsUndoHistoryEmpty() || ColumnData.AnyModified();
    }

    public void Undo()
    {
        UndoSystem.Undo();
    }
    public void Redo()
    {
        UndoSystem.Redo();
    }

    public void BuyULTRAKILL()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        Application.OpenURL(@"devilmayquake.com");
        #else
        Application.OpenURL(@"steam://store/1229490");
        #endif
    }
    public void OpenULTRAKILL()
    {
        Application.OpenURL(@"steam://rungameid/1229490");
    }

    public void ToggleAlwaysShowAxes() => SettingsManager.values.alwaysShowAxes.Invert();
    public bool GetAlwaysShowAxes() => SettingsManager.values.alwaysShowAxes;

    public void SaveSelection() => ColumnData.SaveSelection();
    public bool CanSaveSelection() => ColumnData.AmountOfSubscribedForChanges > 0;
    public void LoadSelection() => LoadSelectionWindow.instance.Open();
    public bool CanLoadSelection() => ColumnData.HasSavedSelection;
}
