using System;
using System.Collections;
using System.Collections.Generic;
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
        ColumnData.SyncronizeAll();
    }
    public void ApplyRedo()
    {
        foreach (UndoCellData data in undoCellDatas)
        {
            data.ApplyRedo();
        }
        ColumnData.SyncronizeAll();
    }
}

public struct UndoCellData
{
    public CellData target;
    public bool isPrefabChange;
    public int beforeValue;
    public int afterValue;

    public UndoCellData(CellData target, bool isPrefabChange, int beforeValue, int afterValue)
    {
        this.target = target;
        this.isPrefabChange = isPrefabChange;
        this.beforeValue = beforeValue;
        this.afterValue = afterValue;
    }

    public static UndoCellData FromHeightChange(CellData target, int before, int after)
    {
        return new UndoCellData(target, false, before, after);
    }
    public static UndoCellData FromHeightChange(CellData target, int before)
    {
        return new UndoCellData(target, false, before, target.height);
    }

    public static UndoCellData FromPrefabChange(CellData target, CellPrefab before, CellPrefab after)
    {
        return new UndoCellData(target, true, (int)before, (int)after);
    }
    public static UndoCellData FromPrefabChange(CellData target, CellPrefab before)
    {
        return new UndoCellData(target, true, (int)before, (int)target.prefab);
    }

    public static void ApplyUndo(UndoCellData data)
    {
        if (data.isPrefabChange)
            data.target.prefab = (CellPrefab)data.beforeValue;
        else
            data.target.SetHeight(data.beforeValue);
    }
    public static void ApplyRedo(UndoCellData data)
    {
        if (data.isPrefabChange)
            data.target.prefab = (CellPrefab)data.afterValue;
        else
            data.target.SetHeight(data.afterValue);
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
