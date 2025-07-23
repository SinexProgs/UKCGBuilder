using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UKCGBuilderHotkeyEnumAttributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HotkeyEnum;

[HotkeyEnum("HotkeyEnum")]
public static class Hotkeys
{
    public static bool MuteAllControls = false;
    
    // Modifier Keys
    public static bool CtrlHeld => Input.GetKey(KeyCode.LeftControl);
    public static bool AltHeld => Input.GetKey(KeyCode.LeftAlt);
    public static bool ShiftHeld => Input.GetKey(KeyCode.LeftShift);


    // Editor General Keys
    public static Binding CreateNew   = new("Create New", KeyCode.LeftControl, KeyCode.N);   // Hold + Down
    public static Binding OpenPattern = new("Open Pattern", KeyCode.LeftControl, KeyCode.O); // Hold + Down
    public static Binding SavePattern = new("Save Pattern", KeyCode.LeftControl, KeyCode.S); // Hold + Down

    public static Binding Undo = new("Undo", KeyCode.LeftControl, KeyCode.Z); // Hold + Down
    public static Binding Redo = new("Redo", KeyCode.LeftControl, KeyCode.Y); // Hold + Down

    // Editor Viewport Keys
    public static Binding SelectAll           = new("Select All", KeyCode.LeftControl, KeyCode.A);            // Hold + Down
    public static Binding DeselectAll         = new("Deselect All", KeyCode.LeftControl, KeyCode.D);          // Hold + Down
    public static Binding SelectPress         = new("Select Press", KeyCode.Mouse0);                          // Down
    public static Binding SelectDrag          = new("Select Drag", KeyCode.Mouse0);                           // Hold
    public static Binding OpenEditCells       = new("Open Edit Cells", KeyCode.Mouse1);                       // Down
    public static Binding RaiseHeight         = new("Raise Height", KeyCode.UpArrow);                         // Down
    public static Binding LowerHeight         = new("Lower Height", KeyCode.DownArrow);                       // Down
    public static Binding IncreaseHeightStep  = new("Increase Height Step", KeyCode.RightBracket);            // Down
    public static Binding DecreaseHeightStep  = new("Decrease Height Step", KeyCode.LeftBracket);             // Down
    public static Binding CopyPrefabToCurrent = new("Copy Prefab To Current", KeyCode.Mouse2);                // Down
    public static Binding OpenTransformWindow = new("Open Transform Window", KeyCode.LeftControl, KeyCode.T); // Down

    public static Binding SwitchToHeightMode = new("Switch To Height Mode", KeyCode.Alpha1); // Down
    public static Binding SwitchToPrefabMode = new("Switch To Prefab Mode", KeyCode.Alpha2); // Down

    // 3D Camera Keys
    public static Binding MoveForward        = new("Move Forward", KeyCode.W);                                   // Hold
    public static Binding MoveBackward       = new("Move Backward", KeyCode.S);                                  // Hold
    public static Binding MoveLeft           = new("Move Left", KeyCode.A);                                      // Hold
    public static Binding MoveRight          = new("Move Right", KeyCode.D);                                     // Hold
    public static Binding MoveUp             = new("Move Up", KeyCode.Space);                                    // Hold
    public static Binding MoveDown           = new("Move Down", KeyCode.C);                                      // Hold
    public static Binding Sprinting          = new("Sprinting", KeyCode.LeftShift);                              // Hold
    public static Binding ToggleOrtho        = new("Toggle Camera Projection", KeyCode.O);                       // Down
    public static Binding MoveOrthoOrigin    = new("Move Orthographic Origin", KeyCode.X);                       // Hold
    public static Binding ResetCurrentView   = new("Reset Current Camera View", KeyCode.LeftControl, KeyCode.R); // Hold + Down
    public static Binding DragRotateCamera   = new("Drag Rotate Camera", KeyCode.Mouse2);                        // Hold
    public static Binding ToggleFullCapture  = new("Toggle Camera Control Mode", KeyCode.Q);                     // Down
    public static Binding DisableFullCapture = new("Disable Full Capture", KeyCode.Escape);                      // Down

    // Menu Keys
    public static Binding OpenHelp = new("Open Help", KeyCode.F1); // Down

    public static string Serialize()
    {
        StringBuilder sb = new();
        for (Hotkey i = Hotkey.CreateNew; i < Hotkey.Length; i++)
        {
            sb.Append((char)i);
            var keys = i.GetBinding().Serialize();
            sb.Append(keys.key1);
            sb.Append(keys.key2);
            sb.Append(keys.key3);
            //if (i != lastKey)
                //sb.AppendLine();
        }
        return sb.ToString();
    }
    public static void Deserialize(string text)
    {
        for (int i = 0; i < text.Length;)
        {
            ((Hotkey)text[i++]).GetBinding().Deserialize(text[i++], text[i++], text[i++]);
        }
    }

    public static void ResetAll()
    {
        for (Hotkey i = Hotkey.CreateNew; i < Hotkey.Length; i++)
        {
            i.GetBinding().Reset();
        }
    }
}

public static class AdvancedHotkeys
{
    // Property getters
    // Editor Viewport Keys
    public static int HeightChange { get
    {
        int heightChange = Mathf.RoundToInt(Input.mouseScrollDelta.y);
        if (Hotkeys.RaiseHeight.IsDown()) heightChange += 1;
        if (Hotkeys.LowerHeight.IsDown()) heightChange -= 1;
        return heightChange;
    } }
    public static int HeightStepChange { get
    {
        int change = 0;
        if (Hotkeys.IncreaseHeightStep.IsDown()) change++;
        if (Hotkeys.DecreaseHeightStep.IsDown()) change--;
        return change;
    } }
    
    // 3D Camera Keys
    public static Vector3 CameraMovement { get
    {
        Vector3 movement = Vector3.zero;
        if (Hotkeys.MoveForward.IsHeld()) movement.z += 1;
        if (Hotkeys.MoveBackward.IsHeld()) movement.z -= 1;
        if (Hotkeys.MoveRight.IsHeld()) movement.x += 1;
        if (Hotkeys.MoveLeft.IsHeld()) movement.x -= 1;
        if (Hotkeys.MoveUp.IsHeld()) movement.y += 1;
        if (Hotkeys.MoveDown.IsHeld()) movement.y -= 1;
        return movement;
    } }
    
    // Functions
    // Editor Viewport Keys
    public static void SetEditorMode(ref EditorMode mode)
    {
        if (Hotkeys.SwitchToHeightMode.IsDown())
        {
            var curGO = EventSystem.current.currentSelectedGameObject;
            if (!curGO || !curGO.TryGetComponent<InputField>(out var _))
                mode = EditorMode.Height;
            return;
        }
        if (Hotkeys.SwitchToPrefabMode.IsDown())
        {
            var curGO = EventSystem.current.currentSelectedGameObject;
            if (!curGO || !curGO.TryGetComponent<InputField>(out var _))
                mode = EditorMode.Prefab;
            return;
        }
    }
}