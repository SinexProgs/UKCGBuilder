using System;
using UnityEngine;
using UnityEngine.UI;

public class InfoBar : MonoBehaviour
{
    public GameObject noPatternObjects;
    public GameObject infoObjects;
    [Space]
    public Text positionText;
    public Text cellInfoText;
    //public Text sizeText;

    public static InfoBar instance;

    private readonly Vector2Int undefV2 = -Vector2Int.one;

    private bool patternState;
    
    private CellData observedCell;
    private bool prevNull;
    private int prevX = -1, prevY = -1, prevHeight;
    private CellPrefab prevPrefab;

    void Awake()
    {
        instance = this;
    }
    void Start()
    {
        SessionManager.instance.onPatternStateChanged += SetPatternState;
        SetPatternState(false);
    }

    void LateUpdate()
    {
        if (!patternState) return;
        if (observedCell != null)
        {
            if (CheckChanges())
            {
                UpdateText();
                SetPrevValues();
                prevNull = false;
            }
        }
        else if (!prevNull)
        {
            SetCellDataToNone();
            prevNull = true;
        }

        bool CheckChanges()
        {
            return prevX != observedCell.x || prevY != observedCell.y || prevHeight != observedCell.height ||
                   prevPrefab != observedCell.prefab || prevNull;
        }
        void SetPrevValues()
        {
            prevX = observedCell.x;
            prevY = observedCell.y;
            prevHeight = observedCell.height;
            prevPrefab = observedCell.prefab;
        }
    }

    private void SetPatternState(bool state)
    {
        patternState = state;
        noPatternObjects.SetActive(!patternState);
        infoObjects.SetActive(patternState);
        if (patternState) SetCellDataToNone();
    }

    private static readonly Vector2Int maxPos = new Vector2Int(15, 15);
    
    public void SetCellData(Transform trans) => SetCellData(PatternBuilder3D.instance.FindColumn(trans));
    public void SetCellData(ColumnData column)
    {
        observedCell = column?.cellData;
    }
    public void SetCellData(CellData cell)
    {
        observedCell = cell;
    }

    private void UpdateText()
    {
        positionText.text = $"<color=#ff7f7f>X</color>: {observedCell.x.ToString(), -2} / <color=#7f7fff>Y</color>: {observedCell.y.ToString(), -2}";
        if (observedCell.height < 10 && observedCell.height >= 0)
            cellInfoText.text = $"Height: {observedCell.height.ToString(), 2}  / Prefab: {observedCell.prefab.GetPrefabPrint()}";
        else    
            cellInfoText.text = $"Height: {observedCell.height.ToString(), -3} / Prefab: {observedCell.prefab.GetPrefabPrint()}";
    }
    
    public void SetCellDataToNone()
    {
        const string noneString = "None targeted";
        positionText.text = noneString;
        cellInfoText.text = noneString;
    }
    
    //public void SetSize(Vector2Int size) => sizeText.text = $"W: {size.x.ToString()} / H: {size.y.ToString()}";
}