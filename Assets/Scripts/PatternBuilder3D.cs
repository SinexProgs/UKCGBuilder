using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatternBuilder3D : MonoBehaviour
{
    public ColumnData columnPrefab;

    ColumnData[,] columns = new ColumnData[16, 16];


    public static PatternBuilder3D instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                ColumnData newData = Instantiate(columnPrefab, new Vector3(x, 0, y), Quaternion.identity, transform);
                newData.gameObject.name = "Column_" + x + "_" + y;
                newData.SetXYPos(x, y);
                columns[x, y] = newData;
            }
        }
    }

    public void UpdateData()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                int correctedY = 15 - y;
                CellData curCell = SessionManager.instance.currentPattern[x, correctedY];
                ColumnData curColumn = columns[x, y];
                curColumn.cellData = curCell;
                curColumn.Synchronize();
            }
        }
    }

    public ColumnData FindColumn(int x, int y)
    {
        return columns[x, y];
    }
    public ColumnData FindColumn(Transform trans)
    {
        var pos = trans.position;
        int x = Mathf.RoundToInt(pos.x);
        int y = Mathf.RoundToInt(pos.z);
        return columns[x, y];
    }
    public Vector2Int GetColumnPos(Transform trans)
    {
        var pos = trans.position;
        int x = Mathf.RoundToInt(pos.x);
        int y = Mathf.RoundToInt(pos.z);
        return new Vector2Int(x, y);
    }

    public void SetHoveredColumn(Transform trans)
    {
        FindColumn(trans).UserHovered();
    }
    public void SetUnhoveredColumn(Transform trans)
    {
        FindColumn(trans).UserUnhovered();
    }

    public void ToggleSelectedColumn(Transform trans)
    {
        FindColumn(trans).ToggleSelected();
    }
    public void ToggleFakeSelectColumn(Transform trans)
    {
        FindColumn(trans).SetFakeSelection();
    }
    public void SetFakeSelectionColumn(Transform trans, bool select)
    {
        FindColumn(trans).SetFakeSelection(select);
    }
    public void SetSelectedOnColumn(Transform trans)
    {
        FindColumn(trans).SetSelectedOn();
    }
    public void SetSelectedOffColumn(Transform trans)
    {
        FindColumn(trans).SetSelectedOff();
    }
    public bool GetSelectedColumn(Transform trans)
    {
        return FindColumn(trans).GetSelected();
    }
    public CellPrefab GetColumnPrefab(Transform trans)
    {
        return FindColumn(trans).cellData.prefab;
    }

    public void ApplyChange(Transform trans, CellChange change)
    {
        FindColumn(trans).ApplyChange(change);
    }
    public void TogglePrefab(Transform trans, CellPrefab prefab)
    {
        FindColumn(trans).TogglePrefab(prefab);
    }
    public void SetFakePrefab(Transform trans, CellPrefab prefab)
    {
        FindColumn(trans).SetFakePrefab(prefab);
    }
    public void SetFakePrefab(Transform trans, CellPrefab prefab, bool resetPrefab)
    {
        FindColumn(trans).SetFakePrefab(prefab, resetPrefab);
    }
    public void FloodFillSelection(Transform trans)
    {
        ColumnData column = FindColumn(trans);
        column.FloodFillSelect(ref columns, column.cellData.height, !column.GetSelected());
    }
    public void FloodFillPrefab(Transform trans, CellPrefab prefab)
    {
        ColumnData column = FindColumn(trans);
        if (column.cellData.prefab == CellPrefab.None && prefab == CellPrefab.None) return;
        if (column.cellData.prefab == prefab) prefab = CellPrefab.None;
        column.FloodFillPrefab(ref columns, column.cellData.height, column.cellData.prefab, prefab);
    }

    public void SetAllUnhovered()
    {
        foreach (ColumnData columnData in columns)
        {
            columnData.UserUnhovered();
        }
    }
    public void SetAllSelected()
    {
        foreach (ColumnData columnData in columns)
        {
            columnData.SetSelectedOn();
        }
        UndoSystem.StartNewRecord();
    }
    public void SetAllUnselected()
    {
        foreach (ColumnData columnData in columns)
        {
            columnData.SetSelectedOff();
        }
        UndoSystem.StartNewRecord();
    }
    public void ToggleAllSelected()
    {
        foreach (ColumnData columnData in columns)
        {
            columnData.ToggleSelected();
        }
        UndoSystem.StartNewRecord();
    }
    public void CleanupAllStairs()
    {
        int count = 0;
        foreach (ColumnData columnData in columns)
        {
            if (columnData.CleanupUnusedStairs()) count++;
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
        MessageText.DisplayMessage($"Cleaned up {count.ToString()} unused stairs.");
    }

    public void FlipX()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                columns[x, y].SwapDataWith(columns[15-x, y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void FlipY()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                columns[x, y].SwapDataWith(columns[x, 15-y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void Rotate90CW()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = x; y < 16; y++)
            {
                columns[x, y].SwapDataWith(columns[y, x]);
            }
        }
        FlipY();
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void Rotate90CCW()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = x; y < 16; y++)
            {
                columns[x, y].SwapDataWith(columns[y, x]);
            }
        }
        FlipX();
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void Rotate180()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                columns[x, y].SwapDataWith(columns[15-x, 15-y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void MirrorXPos()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                columns[15-x, y].CopyDataTo(columns[x, y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void MirrorXNeg()
    {
        for (int x = 0; x < 8; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                columns[x, y].CopyDataTo(columns[15-x, y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void MirrorYPos()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                columns[x, 15-y].CopyDataTo(columns[x, y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
    public void MirrorYNeg()
    {
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 8; y++)
            {
                columns[x, y].CopyDataTo(columns[x, 15-y]);
            }
        }
        UndoSystem.StartNewRecord();
        ColumnData.SynchronizeAll();
    }
}
