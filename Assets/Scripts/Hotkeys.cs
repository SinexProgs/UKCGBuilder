using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class Hotkeys
{
    // Modifier Keys
    public static bool CtrlHolded => Input.GetKey(KeyCode.LeftControl);
    public static bool AltHolded => Input.GetKey(KeyCode.LeftAlt);
    public static bool ShiftHolded => Input.GetKey(KeyCode.LeftShift);


    // Editor General Keys
    public static bool CreateNew => CtrlHolded && Input.GetKeyDown(KeyCode.N);
    public static bool OpenPattern => CtrlHolded && Input.GetKeyDown(KeyCode.O);
    public static bool SavePattern => CtrlHolded && Input.GetKeyDown(KeyCode.S);

    public static bool Undo => CtrlHolded && Input.GetKeyDown(KeyCode.Z);
    public static bool Redo => CtrlHolded && Input.GetKeyDown(KeyCode.Y);

    // Editor Viewport Keys
    public static bool SelectAll => CtrlHolded && Input.GetKeyDown(KeyCode.A);
    public static bool DeselectAll => CtrlHolded && Input.GetKeyDown(KeyCode.D);
    public static bool SelectPress => Input.GetMouseButtonDown(0);
    public static bool SelectDrag => Input.GetMouseButton(0);
    public static bool OpenEditCells => Input.GetMouseButtonDown(1);
    public static bool RaiseHeight => Input.GetKeyDown(KeyCode.UpArrow);
    public static bool LowerHeight => Input.GetKeyDown(KeyCode.DownArrow);
    public static bool IncreaseHeightStep => Input.GetKeyDown(KeyCode.RightBracket);
    public static bool DecreaseHeightStep => Input.GetKeyDown(KeyCode.LeftBracket);
    public static bool CopyPrefabToCurrent => Input.GetMouseButtonDown(2);
    
    public static bool SwitchToHeightMode => Input.GetKeyDown(KeyCode.Alpha1);
    public static bool SwitchToPrefabMode => Input.GetKeyDown(KeyCode.Alpha2);

    // 3D Camera Keys
    public static bool MoveForward => Input.GetKey(KeyCode.W);
    public static bool MoveBackward => Input.GetKey(KeyCode.S);
    public static bool MoveLeft => Input.GetKey(KeyCode.A);
    public static bool MoveRight => Input.GetKey(KeyCode.D);
    public static bool MoveUp => Input.GetKey(KeyCode.Space);
    public static bool MoveDown => Input.GetKey(KeyCode.C);
    public static bool Sprinting => Input.GetKey(KeyCode.LeftShift);
    public static bool ToggleOrtho => Input.GetKeyDown(KeyCode.O) && !CtrlHolded;
    public static bool MoveOrthoOrigin => Input.GetKey(KeyCode.X);
    public static bool ResetCurrentView => CtrlHolded && Input.GetKeyDown(KeyCode.R);
    public static bool DragRotateCamera => Input.GetMouseButton(2);
    public static bool ToggleFullCapture => Input.GetKeyDown(KeyCode.Q);
    public static bool DisableFullCapture => Input.GetKeyDown(KeyCode.Escape);
}

public static class AdvancedHotkeys
{
    // Property getters
    // Editor Viewport Keys
    public static int HeightChange { get
    {
        int heightChange = Mathf.RoundToInt(Input.mouseScrollDelta.y);
        if (Hotkeys.RaiseHeight) heightChange += 1;
        if (Hotkeys.LowerHeight) heightChange -= 1;
        return heightChange;
    } }
    public static int HeightStepChange { get
    {
        int change = 0;
        if (Hotkeys.IncreaseHeightStep) change++;
        if (Hotkeys.DecreaseHeightStep) change--;
        return change;
    } }
    
    // 3D Camera Keys
    public static Vector3 CameraMovement { get
    {
        Vector3 movement = Vector3.zero;
        if (Hotkeys.MoveForward) movement.z += 1;
        if (Hotkeys.MoveBackward) movement.z -= 1;
        if (Hotkeys.MoveRight) movement.x += 1;
        if (Hotkeys.MoveLeft) movement.x -= 1;
        if (Hotkeys.MoveUp) movement.y += 1;
        if (Hotkeys.MoveDown) movement.y -= 1;
        return movement;
    } }
    
    // Functions
    // Editor Viewport Keys
    public static void SetEditorMode(ref EditorMode mode)
    {
        if (Hotkeys.SwitchToHeightMode)
        {
            var curGO = EventSystem.current.currentSelectedGameObject;
            if (!curGO || !curGO.TryGetComponent<InputField>(out var _))
                mode = EditorMode.Height;
            return;
        }
        if (Hotkeys.SwitchToPrefabMode)
        {
            var curGO = EventSystem.current.currentSelectedGameObject;
            if (!curGO || !curGO.TryGetComponent<InputField>(out var _))
                mode = EditorMode.Prefab;
            return;
        }
    }
}