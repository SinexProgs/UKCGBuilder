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

    [UnityEngine.ContextMenu("Reset All Nav")]
    void ResetAllNav()
    {
        foreach (var sel in Selectable.allSelectablesArray)
        {
            var nav = sel.navigation;
            nav.mode = Navigation.Mode.None;
            sel.navigation = nav;
        }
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
    void Update()
    {
        var settings = SettingsManager.settings;
        var values = SettingsManager.values;
        
        bool modeIsPrefab = SettingsManager.values.editorMode == EditorMode.Prefab;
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

        var selectedPrefab = PrefabModeWindow.instance.value;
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

    //const string input = "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 5, 4, 3, 2, 1, 0, 1, 2, 3, 4, 5, 0, 0, 0, 0, 0, 10, 9, 8, 7, 6, 5, 6, 7, 8, 9, 10, 0, 0, 0, 0, 0, 15, 14, 13, 12, 11, 10, 11, 12, 13, 14, 15, 0, 0, 0, 0, 0, 20, 19, 18, 17, 16, 15, 16, 17, 18, 19, 20, 0, 0, 0, 0, 0, 25, 24, 23, 22, 21, 20, 21, 22, 23, 24, 25, 0, 0, 0, 0, 0, 30, 29, 28, 27, 26, 25, 26, 27, 28, 29, 30, 0, 0, 0, 0, 0, 35, 34, 33, 32, 31, 30, 31, 32, 33, 34, 35, 0, 0, 0, 0, 0, 40, 39, 38, 37, 36, 35, 36, 37, 38, 39, 40, 0, 0, 0, 0, 0, 45, 44, 43, 42, 41, 40, 41, 42, 43, 44, 45, 0, 0, 0, 0, 0, 50, 49, 48, 47, 46, 45, 46, 47, 48, 49, 50, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0";
    //const string input = "12, 87, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 54, 32, 78, 90, 43, 21, 67, 89, 12, 76, 98, 23, 56, 34, 11, 45, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 76, 98, 45, 67, 89, 11, 90, 21, 12, 87, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 76, 98, 45, 21, 12, 87, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 76, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 78, 90, 21, 12, 87, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 76, 98, 23, 56, 34, 76, 98, 45, 67, 89, 11, 43, 65, 78, 90, 21, 12, 87, 89, 11, 43, 65, 78, 90, 21, 12, 87, 23, 56, 34, 76, 98, 45, 67, 67, 89, 12, 43, 65, 78, 23, 56, 34, 76, 98, 45, 21, 90, 11, 22";
    //const string input = "4, 49, 23, -20, -38, -47, -26, 19, -23, -36, -44, 31, -10, -42, 22, 18, 38, -28, -46, 48, 46, -35, -12, -25, -12, -15, 8, -17, -20, 5, -11, 2, 30, -19, -38, 9, 2, -21, 6, -8, -39, 5, 3, -14, 5, 4, 8, -14, 24, 0, -40, -50, -15, 49, -43, 3, -29, 0, 6, -37, 4, -23, -11, 36, -19, 28, -50, 33, -48, -44, 29, -23, -23, 5, -13, 10, 38, -47, 26, -35, 21, -15, -37, -31, -18, -39, 44, 27, -10, 1, 7, 6, -43, 25, -16, 21, 34, -43, 6, 5, 0, 3, 5, -29, 9, -34, -27, -12, 1, -13, 2, -23, -41, 14, -8, -49, -26, 4, 6, -50, -23, 8, 9, 7, -36, 9, -14, 4, 19, 7, -22, -17, -11, -23, 2, -18, 8, 4, 9, 5, 3, -38, -10, -29, -48, -44, -17, -30, -21, -39, -42, -19, -18, -11, -34, -20, -45, -19, -18, -39, 25, -26, -34, -50, -45, -37, -45, -27, -32, -12, -37, -12, -27, -50, -31, -23, -50, -48, -25, -50, -45, -43, -50, -50, -10, -20, -42, -50, -31, -31, -39, -45, -36, -26, -20, -44, -18, -23, -48, -13, -38, -42, -20, 8, -46, 2, 0, 9, -38, -20, -37, 3, -14, -10, 1, -6, -3, -19, -2, -5, -6, -6, -43, -1, -27, 6, -7, -29, -50, -9, -30, -47, 3, 24, -4, -47, -2, -20, -50, -35, 41, 8, 28, 0, 16, -31, -40, 7, 28, -25, 6, -45, -30, -38, -23, -46";
    //const string input = "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 3, 2, 1, 0, 1, 2, 3, 0, 3, 2, 1, 0, 1, 2, 3, 0, 7, 6, 5, 4, 5, 6, 7, 0, 7, 6, 5, 4, 5, 6, 7, 0, 11, 10, 9, 8, 9, 10, 11, 0, 11, 10, 9, 8, 9, 10, 11, 0, 15, 14, 13, 12, 13, 14, 15, 0, 15, 14, 13, 12, 13, 14, 15, 0, 19, 18, 17, 16, 17, 18, 19, 0, 19, 18, 17, 16, 17, 18, 19, 0, 23, 22, 21, 20, 21, 22, 23, 0, 23, 22, 21, 20, 21, 22, 23, 0, 27, 26, 25, 24, 25, 26, 27, 0, 27, 26, 25, 24, 25, 26, 27, 0, 31, 30, 29, 28, 29, 30, 31, 0, 31, 30, 29, 28, 29, 30, 31, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0";
    //const string input = "0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 0, 0, 1, 0, 0, 0, 0, 1, 0, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 1, 1, 1, 1, 1, 1, 0, 1, 1, 1, 1, 1, 1, 1, 1, 0, 0, 0, 1, 0, 1, 0, 0, 0, 0, 0, 0, 1, 0, 0, 1, 0, 0, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 1, 0";
    /*const string input = "6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 6, 5, 5, 4, 4, 4, 3, 3, 3, 2, 2, 2, 1, 1, 0, 6, 5, 5, 4, 4, 3, 3, 3, 2, 2, 2, 1, 1, 0, 0, 0, 7, 6, 5, 5, 4, 3, 3, 2, 2, 2, 1, 1, 0, 0, 0, 0, 8, 7, 6, 5, 5, 4, 3, 2, 2, 1, 1, 0, 0, 0, 0, 0, 9, 8, 7, 6, 5, 4, 3, 2, 2, 1, 1, 0, 0, 0, 0, 0, 10, 9, 8, 7, 6, 5, 4, 3, 2, 2, 1, 1, 1, 1, 1, 1, 10, 10, 9, 8, 7, 6, 5, 4, 3, 2, 2, 2, 2, 2, 2, 2, 10, 10, 10, 9, 8, 7, 6, 5, 4, 3, 3, 3, 3, 3, 3, 3, 10, 10, 10, 10, 9, 8, 7, 6, 5, 4, 4, 4, 4, 4, 4, 4, 10, 10, 10, 10, 1, 1, 1, 1, 1, 2, 2, 3, 3, 4, 5, 5, 10, 10, 10, 10, 1, 1, 1, 1, 1, 2, 2, 3, 3, 4, 5, 5, 10, 10, 10, 1, 1, 1, 1, 1, 2, 2, 3, 3, 4, 4, 5, 6, 10, 10, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5, 6, 6, 6, 10, 10, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5, 6, 6, 6, 10, 10, 0, 0, 0, 0, 0, 0, 1, 2, 3, 4, 5, 6, 6, 6";


    void ChatGPTCrap()
    {
        string[] vals = input.Split(", ");
        for (int y = 0; y < 16; y++)
        {
            for (int x = 0; x < 16; x++)
            {
                int index = y * 16 + x;
                int height = int.Parse(vals[index]);
                SessionManager.instance.currentPattern[x, y].height = height;
            }
        }
        SessionManager.instance.UpdateView();
    }*/
    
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
public enum EditorMode { Height, Prefab, Classic }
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