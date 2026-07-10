using System;
using System.Globalization;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class StairCreatorWindow : MonoBehaviour
{
    public Toggle[] stairDirToggles = new Toggle[4];
    public Button autoStairDirButton;
    public InputField stepHeightIF;
    public InputField stepEveryIF;
    public Toggle autoPlacePrefabToggle;
    public Button cancelButton;
    public Button applyButton;

    public static StairCreatorWindow instance;
    
    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        autoStairDirButton.onClick.AddListener(AutoChooseDir);
        cancelButton.onClick.AddListener(Close);
        applyButton.onClick.AddListener(CreateStair);
        
        Close();
    }

    public void CreateStair() => CreateStair(CreateParams());
    public void CreateStair(StairCreatorParameters stairParams)
    {
        if (ColumnData.AmountOfSubscribedForChanges == 0) return;
        var subEvents = SessionManager.instance.cellChangeAction?.GetInvocationList();
        int eventsCount = subEvents.Length;
        ColumnData[] columns = new ColumnData[eventsCount];  
        for (int i = 0; i < eventsCount; i++)
            columns[i] = (ColumnData)subEvents[i].Target;
        int compIndx = stairParams.direction is StairDirection.XPlus or StairDirection.XMinus ? 0 : 1;
        bool minus = stairParams.direction is StairDirection.XMinus or StairDirection.YMinus;
        var minMax = MinMaxColumn(columns, compIndx);
        Vector2Int startPos;
        Vector2Int endPos;
        if (minus)
        {
            startPos = minMax.max.GetPos();
            endPos = minMax.min.GetPos();
        }
        else
        {
            startPos = minMax.min.GetPos();
            endPos = minMax.max.GetPos();
        }
        //int stairPrefabSkip = stairParams.stepHeight >= 0 ? endPos[compIndx] : startPos[compIndx];
        foreach (var column in columns)
        {
            var diff = column.GetPos() - startPos;
            column.ApplyChange(CellChange.HeightAddChange(Math.Abs(diff[compIndx]) * stairParams.stepHeight / stairParams.stepEvery));
            if (stairParams.autoPlacePrefab /*&& column.GetPosComp(compIndx) != stairPrefabSkip*/) column.ApplyChange(CellChange.PrefabChange(CellPrefab.Stairs));
        }
        ColumnData.SynchronizeAll();
        UndoSystem.StartNewRecord();
        Close();
    }

    private (ColumnData min, ColumnData max) MinMaxColumn(ColumnData[] array, int compIndex)
    {
        int minComp = int.MaxValue;
        ColumnData minCol = null;
        int maxComp = int.MinValue;
        ColumnData maxCol = null;
        foreach (var column in array)
        {
            int curComp = column.GetPosComp(compIndex);
            if (curComp <= minComp)
            {
                minComp = curComp;
                minCol = column;
            }
            if (curComp >= maxComp)
            {
                maxComp = curComp;
                maxCol = column;
            }
        }
        return (minCol, maxCol);
    }

    public StairCreatorParameters CreateParams()
    {
        int stepH = 0;
        int.TryParse(stepHeightIF.text, out stepH);
        int stepE = 0;
        int.TryParse(stepEveryIF.text, out stepE);
        return new StairCreatorParameters
        {
            direction = GetCurStairDir(),
            stepHeight = stepH,
            stepEvery = stepE+1,
            autoPlacePrefab = autoPlacePrefabToggle.isOn
        };
    }

    private StairDirection GetCurStairDir()
    {
        for (int i = 0; i < 4; i++)
        {
            if (stairDirToggles[i].isOn)
            {
                return (StairDirection)i;
            }
        }
        return default;
    }

    private void AutoChooseDir()
    {
        if (ColumnData.AmountOfSubscribedForChanges == 0) return;
        var subEvents = SessionManager.instance.cellChangeAction?.GetInvocationList();
        int eventsCount = subEvents.Length;
        RectInt selectedRect = new RectInt(((ColumnData)subEvents[0].Target).GetPos(), Vector2Int.zero);
        for (int i = 1; i < eventsCount; i++)
        {
            Encapsulate(ref selectedRect, ((ColumnData)subEvents[i].Target).GetPos());
        }
        int resultDir = 0;
        Vector3 camDir = Camera3DController.instance.transform.forward;
        if (selectedRect.width == selectedRect.height)
        {
            if (MathF.Abs(camDir.x) >= MathF.Abs(camDir.z))
                resultDir = camDir.x < 0f ? 1 : 0;
            else
                resultDir = camDir.z < 0f ? 3 : 2;
        }
        else
        {
            int orientShift = selectedRect.width > selectedRect.height ? 0 : 2;
            int signShift = camDir[orientShift] < 0f ? 1 : 0;
            resultDir = orientShift + signShift;
        }
        stairDirToggles[resultDir].isOn = true;

        void Encapsulate(ref RectInt rect, Vector2Int pos)
        {
            if (pos.x > rect.xMax) rect.xMax = pos.x;
            if (pos.x < rect.xMin) rect.xMin = pos.x;
            if (pos.y > rect.yMax) rect.yMax = pos.y;
            if (pos.y < rect.yMin) rect.yMin = pos.y;
        }
    }
    
    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetSiblingIndex(1);
        AutoChooseDir();
    }
    public void Close() => gameObject.SetActive(false);

    public struct StairCreatorParameters
    {
        public StairDirection direction;
        public int stepHeight;
        public int stepEvery;
        public bool autoPlacePrefab;
    }
    
    public enum StairDirection
    {
        XPlus, XMinus, YPlus, YMinus
    }
}