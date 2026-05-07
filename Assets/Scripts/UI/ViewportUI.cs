using SinexProgs.Helpers;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ViewportUI : MonoBehaviour
{
    public bool focused = true;
    [Space]
    public Image crosshair;
    public RectTransform crosshairRect;
    public Sprite smallCrossSprite;
    public Sprite bigCrossSprite;
    [Space]
    public LayerMask columnMask;
    [Space]
    public UnityAction<DragSelection, bool> onDragSelChanged;
    public UnityAction<bool> onDragSelValidate;
    public UnityAction<bool> onDragSelEnded;
    public UnityAction<EditorMode> onModeChanged;

    public static ViewportUI instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {

    }

    RaycastData prevRayData;
    RaycastData startRayData;
    ColumnData lastColumnData;
    bool startTurnedOn = false;
    CellPrefab startPrefab = CellPrefab.None;
    bool dragging = false;

    GameObject lastFocusActivator;
    
    public bool HitAnyColumn { get; private set; } = false;
    
    public void SetFocused(bool focused, GameObject activator)
    {
        if (focused)
        {
            if (lastFocusActivator == activator)
            {
                this.focused = true;
            }
        }
        else
        {
            lastFocusActivator = activator;
            this.focused = false;
        }
    }

    bool changesMade;
    EditorMode prevEditorMode = (EditorMode)int.MaxValue;
    bool immersiveEditingPrefab;
    void Update()
    {
        var settings = SettingsManager.settings;
        var values = SettingsManager.values; 
        
        bool modeIsPrefab = values.editorMode == EditorMode.Prefab ||
                            (values.editorMode == EditorMode.Immersive && immersiveEditingPrefab);
        //PrefabModeWindow.instance.gameObject.SetActive(modeIsPrefab);

        crosshair.gameObject.SetActive(SessionManager.instance.view3D && Camera3DController.instance.fullCaptureMode);
        Sprite crosshairSprite = settings.bigCrosshair ? bigCrossSprite : smallCrossSprite;
        crosshair.sprite = crosshairSprite;
        crosshairRect.sizeDelta = Vector2.one * crosshairSprite.pixelsPerUnit;
        /*bool mouse = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2);
        if (Input.anyKeyDown && !mouse)
            EventSystem.current.SetSelectedGameObject(null);*/
        if (prevEditorMode != values.editorMode)
        {
            prevEditorMode = values.editorMode;
            if (onModeChanged != null)
                onModeChanged.Invoke(prevEditorMode);
        }

        Camera3DController.instance.allowControl = focused;
        if (!focused || !SessionManager.instance.patternOpened || ScreenshotWindow.instance.gameObject.activeSelf || UsefulFunctions.IsOverUI()) return;
        Ray ray = Camera3DController.instance.cam.ScreenPointToRay(Input.mousePosition);
        bool hit = Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, columnMask);
        HitAnyColumn = hit;
        RaycastData rayData = new RaycastData(hit, hitInfo);
        //print(hitInfo.transform.gameObject.name);
        bool diffColumn = false;
        if (!prevRayData.Equal(rayData))
        {
            diffColumn = true;
            if (prevRayData.hit)
                PatternBuilder3D.instance.SetUnhoveredColumn(prevRayData.trans);
            prevRayData = rayData;
            CellData infoTextData = null;
            if (hit)
            {
                lastColumnData = PatternBuilder3D.instance.FindColumn(hitInfo.transform);
                infoTextData = lastColumnData.cellData;
                lastColumnData.UserHovered(); //PatternBuilder3D.instance.SetHoveredColumn(hitInfo.transform);
            }
            InfoBar.instance.SetCellData(infoTextData);
        }

        var selectedPrefab = values.selectedPrefab;
        if (Hotkeys.SelectPress.IsDown())
        {
            if (hit)
            {
                startTurnedOn = PatternBuilder3D.instance.GetSelectedColumn(hitInfo.transform);
                startPrefab = PatternBuilder3D.instance.GetColumnPrefab(hitInfo.transform);
                if (values.selectionDrag != SelectionDrag.FloodFill)
                {
                    if (modeIsPrefab)
                        //PatternBuilder3D.instance.TogglePrefab(hitInfo.transform, selectedPrefab);
                        PatternBuilder3D.instance.SetFakePrefab(hitInfo.transform, selectedPrefab);
                    else
                        //PatternBuilder3D.instance.ToggleSelectedColumn(hitInfo.transform);
                        PatternBuilder3D.instance.ToggleFakeSelectColumn(hitInfo.transform);
                }
                else
                {
                    if (modeIsPrefab)
                        PatternBuilder3D.instance.FloodFillPrefab(hitInfo.transform, selectedPrefab);
                    else
                        PatternBuilder3D.instance.FloodFillSelection(hitInfo.transform);
                }
                startRayData = rayData;
            }
            else
            {
                SessionManager.ApplyChanges(CellChange.UnselectChange);
            }
            dragging = true;
        }
        else if (Hotkeys.SelectDrag.IsHeld())
        {
            if (hit && diffColumn)
            {
                switch (values.selectionDrag)
                {
                    case SelectionDrag.Brush:
                        if (modeIsPrefab)
                        {
                            /*var column = PatternBuilder3D.instance.FindColumn(hitInfo.transform);
                            if (startPrefab == selectedPrefab)
                                column.ApplyChange(CellChange.PrefabChange(CellPrefab.None));
                            else
                                column.ApplyChange(CellChange.PrefabChange(selectedPrefab));*/
                            PatternBuilder3D.instance.SetFakePrefab(hitInfo.transform, selectedPrefab, startPrefab == selectedPrefab);
                        }
                        else
                        {
                            /*if (startTurnedOn)
                                PatternBuilder3D.instance.SetSelectedOffColumn(hitInfo.transform);
                            else
                                PatternBuilder3D.instance.SetSelectedOnColumn(hitInfo.transform);*/
                            PatternBuilder3D.instance.SetFakeSelectionColumn(hitInfo.transform, !startTurnedOn);
                        }
                        break;
                    case SelectionDrag.InvertBrush:
                        if (modeIsPrefab)
                            //PatternBuilder3D.instance.TogglePrefab(hitInfo.transform, selectedPrefab);
                            PatternBuilder3D.instance.SetFakePrefab(hitInfo.transform, selectedPrefab);
                        else
                            //PatternBuilder3D.instance.ToggleSelectedColumn(hitInfo.transform);
                            PatternBuilder3D.instance.ToggleFakeSelectColumn(hitInfo.transform);
                        break;
                    case SelectionDrag.FillRect:
                        ColumnData.ResetAllFakeSelectedSelected();
                        onDragSelChanged?.Invoke(new DragSelection(startRayData.trans, hitInfo.transform, false, DragSelection.DragShape.Rect, startTurnedOn, startPrefab, selectedPrefab), modeIsPrefab);
                        onDragSelValidate?.Invoke(modeIsPrefab);
                        break;
                    case SelectionDrag.OutlineRect:
                        ColumnData.ResetAllFakeSelectedSelected();
                        onDragSelChanged?.Invoke(new DragSelection(startRayData.trans, hitInfo.transform, true, DragSelection.DragShape.Rect, startTurnedOn, startPrefab, selectedPrefab), modeIsPrefab);
                        onDragSelValidate?.Invoke(modeIsPrefab);
                        break;
                    case SelectionDrag.FillCircle:
                        ColumnData.ResetAllFakeSelectedSelected();
                        onDragSelChanged?.Invoke(new DragSelection(startRayData.trans, hitInfo.transform, false, DragSelection.DragShape.Circle, startTurnedOn, startPrefab, selectedPrefab), modeIsPrefab);
                        onDragSelValidate?.Invoke(modeIsPrefab);
                        break;
                    case SelectionDrag.OutlineCircle:
                        ColumnData.ResetAllFakeSelectedSelected();
                        onDragSelChanged?.Invoke(new DragSelection(startRayData.trans, hitInfo.transform, true, DragSelection.DragShape.Circle, startTurnedOn, startPrefab, selectedPrefab), modeIsPrefab);
                        onDragSelValidate?.Invoke(modeIsPrefab);
                        break;
                    case SelectionDrag.Line:
                        ColumnData.ResetAllFakeSelectedSelected();
                        onDragSelChanged?.Invoke(new DragSelection(startRayData.trans, hitInfo.transform, false, DragSelection.DragShape.Line, startTurnedOn, startPrefab, selectedPrefab), modeIsPrefab);
                        onDragSelValidate?.Invoke(modeIsPrefab);
                        break;
                }
            }

            if (modeIsPrefab) ColumnData.SyncronizeAll();
            dragging = true;
        }
        else if (dragging)
        {
            if (modeIsPrefab) ColumnData.SyncronizeAll();
            startRayData = default;
            dragging = false;
            onDragSelEnded.Invoke(modeIsPrefab);
            UndoSystem.StartNewRecord();
        }
        int heightChange = AdvancedHotkeys.HeightChange * values.heightStep;
        if (heightChange != 0)
        {
            if (ColumnData.AmountOfSubscribedForChanges > 0)
                SessionManager.ApplyChanges(CellChange.HeightAddChange(heightChange));
            else if (hit)
            {
                lastColumnData.ApplyChange(CellChange.HeightAddChange(heightChange));
                ColumnData.SyncronizeAll();
            }
            changesMade = true;
        }
        if (Hotkeys.OpenEditCells.IsDown() && ColumnData.AmountOfSubscribedForChanges > 0)
        {
            CellData firstCell = PatternBuilder3D.instance.FindColumn(0, 0).cellData;
            if (hit) firstCell = PatternBuilder3D.instance.FindColumn(hitInfo.transform).cellData;
            else firstCell = ColumnData.FirstSelected.cellData;
            EditCellsWindow.instance.Open(firstCell.prefab, firstCell.height);
        }
        if (Hotkeys.SelectAll.IsDown()) PatternBuilder3D.instance.SetAllSelected();
        if (Hotkeys.DeselectAll.IsDown()) PatternBuilder3D.instance.SetAllUnselected();
        /*if (Input.GetKeyDown(KeyCode.V))
        {
            SettingsManager.values.prefabFilterFlag ^= PrefabFilterFlag.Hideous;
        }
        print(SettingsManager.values.prefabFilterFlag & PrefabFilterFlag.Hideous);*/
        //if (Input.GetKeyDown(KeyCode.G)) ChatGPTCrap();
    }
    
    struct RaycastData
    {
        public bool hit;
        public Transform trans;

        public RaycastData(bool hit, Transform trans)
        {
            this.hit = hit;
            this.trans = trans;
        }
        public RaycastData(bool hit, RaycastHit hitInfo)
        {
            this.hit = hit;
            this.trans = hitInfo.transform;
        }

        public bool Equal(RaycastData other)
        {
            return other.hit == this.hit && other.trans == this.trans;
        }
    }
}

public enum SelectionDrag { Brush, InvertBrush, FillRect, OutlineRect, FillCircle, OutlineCircle, Line, FloodFill }
public enum EditorMode { Height, Prefab, Immersive }
[Flags] public enum PrefabFilterFlag : byte
{
    None = 0,
    Melee = 1,
    Projectile = 2,
    JumpPad = 4,
    Stairs = 8,
    Hideous = 16,
    All = 31
}

public struct DragSelection
{
    public enum DragShape { Rect, Circle, Line }
    
    public int xStart, yStart;
    public int xEnd, yEnd;
    public bool outline;
    public DragShape shape;
    public bool turnToSelection;
    public CellPrefab turnToPrefab;
    public bool negPrefab;

    public DragSelection(Transform start, Transform end, bool outline, DragShape shape, bool firstSelected, CellPrefab firstPrefab, CellPrefab selectedPrefab)
    {
        this.outline = outline;
        //this.circle = circle;
        this.shape = shape;
        this.turnToSelection = !firstSelected;
        if (firstPrefab == selectedPrefab && selectedPrefab != CellPrefab.None)
        {
            this.turnToPrefab = CellPrefab.None;
            this.negPrefab = true;
        }
        else
        {
            this.turnToPrefab = selectedPrefab;
            this.negPrefab = false;
        }
        (int x, int y) startPos = GetPositionFromTransform(start);
        (int x, int y) endPos = GetPositionFromTransform(end);

        if (shape == DragShape.Line)
        {
            xStart = startPos.x; xEnd = endPos.x; 
            yStart = startPos.y; yEnd = endPos.y;
        }
        else
        {
            if (startPos.x > endPos.x)
            { xStart = endPos.x; xEnd = startPos.x; }
            else
            { xStart = startPos.x; xEnd = endPos.x; }

            if (startPos.y > endPos.y)
            { yStart = endPos.y; yEnd = startPos.y; }
            else
            { yStart = startPos.y; yEnd = endPos.y; }
        }
    }

    public bool IsSelected(Transform trans)
    {
        (int x, int y) position = GetPositionFromTransform(trans);
        return IsSelected(position.x, position.y);
    }
    public bool IsSelected(int x, int y)
    {
        switch (shape)
        {
            case DragShape.Rect:
                return IsRectSelected(x, y);
            case DragShape.Circle:
                return IsCircleSelected(x, y);
            case DragShape.Line:
                return IsLineSelected(x, y);
            default:
                Debug.LogError("Invalid shape!");
                return UnityEngine.Random.value > 0.5f;
        }
    }

    bool IsRectSelected(int x, int y)
    {
        if (outline)
        {
            bool a = x == xStart || x == xEnd || y == yStart || y == yEnd;
            bool b = x >= xStart && x <= xEnd && y >= yStart && y <= yEnd;
            return a && b;
        }
        else
        {
            return x >= xStart && x <= xEnd && y >= yStart && y <= yEnd;
        }
    }
    bool IsCircleSelected(int x, int y)
    {
        int width = xEnd - xStart + 1;
        int height = yEnd - yStart + 1;
        x -= xStart;
        y -= yStart;
        float cX = -0.5f * (width - 2 * (x + 0.5f));
        float cY = -0.5f * (height - 2 * (y + 0.5f));
        float ratio = (float)width / height;
        float hWidth = width / 2f;
        float sqrRadius = hWidth * hWidth;
        
        if (outline)
        {
            return CheckPoint(cX, cY, sqrRadius, ratio) &&
                   !(CheckPoint(cX + 1, cY, sqrRadius, ratio) &&
                     CheckPoint(cX - 1, cY, sqrRadius, ratio) &&
                     CheckPoint(cX, cY + 1, sqrRadius, ratio) &&
                     CheckPoint(cX, cY - 1, sqrRadius, ratio));
        }
        else
        {
            return CheckPoint(cX, cY, sqrRadius, ratio);
        }
        
        bool CheckPoint(float x, float y, float sqrRadius, float ratio)
        {
            y *= ratio;
            return x * x + y * y <= sqrRadius;
        }
    }

    /*static bool PointInsideEllipse(float x, float y, float xMin, float xMax, float yMin, float yMax)
    {
        float hWidth = (xMax - xMin) * 0.5f;
        float hHeight = (yMax - yMin) * 0.5f;
        return PointInsideEllipse(x - xMin - hWidth, y - yMin - hHeight, hWidth, hHeight);
    }
    static bool PointInsideEllipse(float x, float y, float hWidth, float hHeight)
    {
        return PointInsideEllipseRadius(x, y, hWidth, hWidth / hHeight);
    }
    static bool PointInsideEllipseRadius(float x, float y, float radius, float ratio)
    {
        return EllipseSqrDistance(x, y, ratio) <= radius * radius;
        
        float EllipseSqrDistance(float x, float y, float ratio)
        {
            y *= ratio;
            return x * x + y * y;
        }
    }*/
    
    bool IsLineSelected(int x, int y)
    {
        if ((x == xStart && y == yStart) || (x == xEnd && y == yEnd)) return true;

        int dx = Mathf.Abs(xEnd - xStart);
        int dy = Mathf.Abs(yEnd - yStart);
        int sx = (xStart < xEnd) ? 1 : -1;
        int sy = (yStart < yEnd) ? 1 : -1;
        int err = dx - dy;
        int safeCheck = 0;

        while ((xStart != xEnd || yStart != yEnd) && safeCheck < 256)
        {
            if (xStart == x && yStart == y)
            {
                return true;
            }

            int e2 = err * 2;
            if (e2 > -dy)
            {
                err -= dy;
                xStart += sx;
            }
            if (e2 < dx)
            {
                err += dx;
                yStart += sy;
            }
            safeCheck++;
        }
        if (safeCheck >= 256) Debug.LogError("Line was too long!");

        return false;
    }

    static (int, int) GetPositionFromTransform(Transform trans)
    {
        if (!trans) return (-1, -1);
        var position = trans.position;
        int x = Mathf.RoundToInt(position.x);
        int y = Mathf.RoundToInt(position.z);
        return (x, y);
    }
}