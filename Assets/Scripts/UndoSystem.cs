using System;
using System.Collections;
using System.Collections.Generic;
using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.Events;

public static class UndoSystem
{
    public static LimitedList<UndoData> undoHistory = new LimitedList<UndoData>(100);
    public static LimitedList<UndoData> redoHistory = new LimitedList<UndoData>(100);

    //public static UnityAction onUndoOrEndRecord;
    public static UnityAction onUndoRecord;

    public static void Undo()
    {
        StartNewRecord();
        if (undoHistory.IsEmpty) return;
        UndoData undoneData = undoHistory.RemoveAndReturnLast();
        undoneData.ApplyUndo();
        redoHistory.Add(undoneData);
    }
    public static void Redo()
    {
        if (redoHistory.IsEmpty) return;
        UndoData redoneData = redoHistory.RemoveAndReturnLast();
        redoneData.ApplyRedo();
        undoHistory.Add(redoneData);
    }

    private static UndoData currentUndo = UndoData.CreateNew();
    private static bool recordingUndo;
    public static void StartNewRecord()
    {
        if (onUndoRecord == null) return;
        redoHistory.RemoveAll();
        currentUndo = UndoData.CreateNew();
        recordingUndo = true;
        onUndoRecord.Invoke();
        EndRecord();
    }
    public static void AddChangeToCurRecord(UndoCellData data)
    {
        if (!recordingUndo) return;
        currentUndo.Add(data);

        //Debug.LogFormat("Tar: {0} {1}; Bef: {2}; Aft: {3}", data.target.x, data.target.y, data.beforeValue, data.afterValue);
    }
    static void EndRecord()
    {
        undoHistory.Add(currentUndo);
        recordingUndo = false;
        //if (onUndoOrEndRecord != null)
        //    onUndoOrEndRecord.Invoke();
    }

    public static void ClearAll()
    {
        undoHistory.RemoveAll();
        redoHistory.RemoveAll();
    }

    public static void ClearRedos()
    {
        redoHistory.RemoveAll();
    }
}

public struct UndoData
{
    public List<UndoCellData> undoCellDatas;

    public static UndoData CreateNew()
    {
        UndoData data = new UndoData();
        data.undoCellDatas = new List<UndoCellData>();
        return data;
    }

    public void Add(UndoCellData data)
    {
        undoCellDatas.Add(data);
    }

    public void ApplyUndo()
    {
        foreach (UndoCellData data in undoCellDatas)
        {
            data.ApplyUndo();
        }
        ColumnData.SynchronizeAll();
    }
    public void ApplyRedo()
    {
        foreach (UndoCellData data in undoCellDatas)
        {
            data.ApplyRedo();
        }
        ColumnData.SynchronizeAll();
    }
}

public enum UndoChangeType : byte { Height, Prefab, Selection }
public struct UndoCellData
{
    public ColumnData target;
    public UndoChangeType changeType;
    public int beforeValue;
    public int afterValue;

    public UndoCellData(ColumnData target, UndoChangeType changeType, int beforeValue, int afterValue)
    {
        this.target = target;
        this.changeType = changeType;
        this.beforeValue = beforeValue;
        this.afterValue = afterValue;
    }

    public static UndoCellData FromHeightChange(ColumnData target, int before, int after)
    {
        return new UndoCellData(target, UndoChangeType.Height, before, after);
    }
    public static UndoCellData FromHeightChange(ColumnData target, int before)
    {
        return new UndoCellData(target, UndoChangeType.Height, before, target.cellData.height);
    }

    public static UndoCellData FromPrefabChange(ColumnData target, CellPrefab before, CellPrefab after)
    {
        return new UndoCellData(target, UndoChangeType.Prefab, (int)before, (int)after);
    }
    public static UndoCellData FromPrefabChange(ColumnData target, CellPrefab before)
    {
        return new UndoCellData(target, UndoChangeType.Prefab, (int)before, (int)target.cellData.prefab);
    }

    public static UndoCellData FromSelectionChange(ColumnData target, bool before, bool after)
    {
        return new UndoCellData(target, UndoChangeType.Selection, before.ToInt(), after.ToInt());
    }
    public static UndoCellData FromSelectionChange(ColumnData target, bool before)
    {
        Debug.Log($"B{before.ToInt()} A{target.GetSelected().ToInt()}");
        return new UndoCellData(target, UndoChangeType.Selection, before.ToInt(), target.GetSelected().ToInt());
    }

    public static void ApplyUndo(UndoCellData data)
    {
        switch (data.changeType)
        {
            case UndoChangeType.Height:
                data.target.cellData.SetHeight(data.beforeValue);
                break;
            case UndoChangeType.Prefab:
                data.target.cellData.prefab = (CellPrefab)data.beforeValue;
                break;
            case UndoChangeType.Selection:
                Debug.Log($"B{data.beforeValue} A{data.afterValue}");
                data.target.SetSelected(data.beforeValue.ToBool(), true);
                break;
        }
    }
    public static void ApplyRedo(UndoCellData data)
    {
        switch (data.changeType)
        {
            case UndoChangeType.Height:
                data.target.cellData.SetHeight(data.afterValue);
                break;
            case UndoChangeType.Prefab:
                data.target.cellData.prefab = (CellPrefab)data.afterValue;
                break;
            case UndoChangeType.Selection:
                data.target.SetSelected(data.afterValue.ToBool(), true);
                break;
        }
    }
    public void ApplyUndo()
    {
        ApplyUndo(this);
    }
    public void ApplyRedo()
    {
        ApplyRedo(this);
    }
}
