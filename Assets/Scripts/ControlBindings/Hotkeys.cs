using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using UKCGBuilderSourceGenerators.Attributes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using HotkeyEnum;
using SinexProgs.Helpers;

[HotkeyEnum("HotkeyEnum")]
public static class Hotkeys
{
    public static bool MuteAllControls = false;
    
    // Modifier Keys
    public static bool CtrlHeld => Input.GetKey(KeyCode.LeftControl);
    public static bool AltHeld => Input.GetKey(KeyCode.LeftAlt);
    public static bool ShiftHeld => Input.GetKey(KeyCode.LeftShift);


    // Editor General Keys
    [Header("General Keys")]
    public static Binding CreateNew   = new("Create New", KeyCode.LeftControl, KeyCode.N);   // Hold + Down
    public static Binding OpenPattern = new("Open Pattern", KeyCode.LeftControl, KeyCode.O); // Hold + Down
    public static Binding SavePattern = new("Save Pattern", KeyCode.LeftControl, KeyCode.S); // Hold + Down
    [Space]
    public static Binding Undo = new("Undo", KeyCode.LeftControl, KeyCode.Z); // Hold + Down
    public static Binding Redo = new("Redo", KeyCode.LeftControl, KeyCode.Y); // Hold + Down

    // Editor Viewport Keys
    [Header("Edit Keys")]
    public static Binding SwitchToHeightMode = new("Switch To Height Mode", KeyCode.F1);      // Down
    public static Binding SwitchToPrefabMode = new("Switch To Prefab Mode", KeyCode.F2);      // Down
    public static Binding SwitchToImmersiveMode = new("Switch To Combined Mode", KeyCode.F3); // Down
    [Space]
    public static Binding SelectAll           = new("Select All", KeyCode.LeftControl, KeyCode.A);   // Hold + Down
    public static Binding DeselectAll         = new("Deselect All", KeyCode.LeftControl, KeyCode.D); // Hold + Down
    public static Binding SelectPress         = new("Select Press", KeyCode.Mouse0);                 // Down
    public static Binding SelectDrag          = new("Select Drag", KeyCode.Mouse0);                  // Hold
    [Space]
    public static Binding RaiseHeight = new Binding("Raise Height", KeyCode.UpArrow).WithAlt(InputEx.MouseScrollUp);     // Down or Read
    public static Binding LowerHeight = new Binding("Lower Height", KeyCode.DownArrow).WithAlt(InputEx.MouseScrollDown); // Down or Read
    public static Binding IncreaseHeightStep  = new("Increase Height Step", KeyCode.RightBracket); // Down
    public static Binding DecreaseHeightStep  = new("Decrease Height Step", KeyCode.LeftBracket);  // Down
    [Space]
    public static Binding CopyPrefabToCurrent = new("Copy Prefab To Current", KeyCode.Mouse2); // Down
    
    // Combined Mode Keys
    [Header("Combined Mode Exclusive Keys")]
    public static Binding TogglePrefabChangeImMode = new("Toggle Prefab Change", KeyCode.Mouse1); // Down
    public static Binding CycleNextPrefab  = new Binding("Cycle To Next Prefab", KeyCode.UpArrow).WithAlt(InputEx.MouseScrollUp); // Down or Read
    public static Binding CyclePrevPrefab  = new Binding("Cycle To Previous Prefab", KeyCode.DownArrow).WithAlt(InputEx.MouseScrollDown); // Down or Read
    
    // Tools Keys
    [Header("Tools Keys")]
    public static Binding OpenEditCells       = new("Open Edit Cells", KeyCode.Mouse1);                       // Down
    public static Binding OpenTransformWindow = new("Open Transform Window", KeyCode.LeftControl, KeyCode.T); // Down
    public static Binding OpenStairsBuilder   = new("Open Stairs Builder", KeyCode.LeftAlt, KeyCode.S);       // Down
    [Space]
    public static Binding OpenScreenshot = new("Open Screenshot Utility", KeyCode.LeftAlt, KeyCode.Print); // Down
    
    // Brush Keys
    [Header("Brush Keys")]
    //Brush, InvertBrush, FillRect, OutlineRect, FillCircle, OutlineCircle, Line, FloodFill
    public static Binding SwitchToBrush         = new("Brush", KeyCode.Alpha1);                      // Down
    public static Binding SwitchToInvertBrush   = new("Invert Brush", KeyCode.Alpha2);               // Down
    public static Binding SwitchToFillRect      = new("Fill Rect", KeyCode.Alpha3);                  // Down
    public static Binding SwitchToOutlineRect   = new("Outline Rect", KeyCode.Alpha4);               // Down
    public static Binding SwitchToFillCircle    = new("Fill Circle", KeyCode.Alpha5);                // Down
    public static Binding SwitchToOutlineCircle = new("Outline Circle", KeyCode.Alpha6);             // Down
    public static Binding SwitchToLine          = new("Line", KeyCode.Alpha7);                       // Down
    public static Binding SwitchToFloodFill     = new("Flood Fill (or Magic Wand)", KeyCode.Alpha8); // Down

    // 3D Camera Keys
    [Header("Camera Keys")]
    public static Binding MoveForward  = new("Move Forward", KeyCode.W);      // Hold
    public static Binding MoveBackward = new("Move Backward", KeyCode.S);     // Hold
    public static Binding MoveLeft     = new("Move Left", KeyCode.A);         // Hold
    public static Binding MoveRight    = new("Move Right", KeyCode.D);        // Hold
    public static Binding MoveUp       = new("Move Up", KeyCode.Space);       // Hold
    public static Binding MoveDown     = new("Move Down", KeyCode.C);         // Hold
    public static Binding Sprinting    = new("Move Fast", KeyCode.LeftShift); // Hold
    [Space]
    public static Binding ResetCurrentView = new("Reset Current Camera View", KeyCode.LeftControl, KeyCode.R); // Hold + Down
    [Space]
    public static Binding ToggleOrtho     = new("Toggle Camera Projection", KeyCode.O); // Down
    public static Binding MoveOrthoOrigin = new("Move Orthographic Origin", KeyCode.X); // Hold
    [Space]
    public static Binding DragRotateCamera   = new("Drag Rotate Camera", KeyCode.Mouse2);  // Hold
    public static Binding ToggleFullCapture  = new("Toggle Mouse Cursor Lock", KeyCode.Q); // Down
    public static Binding DisableFullCapture = new("Unlock Mouse Cursor", KeyCode.Escape); // Down

    // Menu Keys
    [Header("Misc Keys")]
    public static Binding OpenHelp = new("Open Help", KeyCode.LeftAlt, KeyCode.H); // Down

    public static string Serialize()
    {
        StringBuilder sb = new();
        for (Hotkey i = Hotkey.None + 1; i < Hotkey.Length; i++)
        {
            sb.Append(i.ToString());
            sb.Append(',');
            Binding curBind = i.GetBinding();
            (int key1, int key2, int key3) keys = curBind.Serialize();
            (int key1, int key2, int key3) altKeys = curBind.SerializeAlt();
            sb.Append(keys.key1.ToString(CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(keys.key2.ToString(CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(keys.key3.ToString(CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(altKeys.key1.ToString(CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(altKeys.key2.ToString(CultureInfo.InvariantCulture));
            sb.Append(',');
            sb.Append(altKeys.key3.ToString(CultureInfo.InvariantCulture));
            sb.AppendLine();
        }
        return sb.ToString();
    }
    public static void Deserialize(string text)
    {
        StringReader reader = new(text);
        // Checks that the string isn't a null and stores it in curLine variable (wonders of C# syntax)
        while (reader.ReadLine() is { } curLine)
        {
            const int paramCount = 1 + 3 + 3;
            string[] values = curLine.Split(',', paramCount, StringSplitOptions.RemoveEmptyEntries);
            if (values.Length != paramCount)
            {
                Debug.LogError($"Invalid controls values count ({values.Length})!");
                continue;
            }
            if (!Enum.TryParse(values[0], false, out Hotkey hotkey))
            {
                Debug.LogError($"Hotkey of name \"{values[0]}\" doesn't exist!");
                continue;
            }
            if (!TryParseKey(values[1], out int key1)) continue;
            if (!TryParseKey(values[2], out int key2)) continue;
            if (!TryParseKey(values[3], out int key3)) continue;
            if (!TryParseKey(values[4], out int altKey1)) continue;
            if (!TryParseKey(values[5], out int altKey2)) continue;
            if (!TryParseKey(values[6], out int altKey3)) continue;
            Binding curBind = hotkey.GetBinding();
            curBind.Deserialize(key1, key2, key3);
            curBind.DeserializeAlt(altKey1, altKey2, altKey3);
        }

        bool TryParseKey(string raw, out int key)
        {
            if (!int.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out key))
            {
                Debug.LogError($"Invalid key value ({raw})!");
                return false;
            }
            return true;
        }
    }

    public static void ResetAll()
    {
        for (Hotkey i = Hotkey.None + 1; i < Hotkey.Length; i++)
        {
            i.GetBinding().Reset();
        }
    }
    
    private static Binding WithAlt(this Binding bind, 
        KeyCode altkey1 = KeyCode.None, KeyCode altkey2 = KeyCode.None, KeyCode altkey3 = KeyCode.None)
    {
        bind.altKeys = new Keys(altkey1, altkey2, altkey3);
        bind.SetOriginalAltKeys(bind.altKeys);
        return bind;
    }
}

public static class AdvancedHotkeys
{
    // Property getters
    // Editor Viewport Keys
    public static int HeightChange =>
        Mathf.RoundToInt(Hotkeys.RaiseHeight.GetValueDownRepeated() - Hotkeys.LowerHeight.GetValueDownRepeated());

    public static int HeightStepChange { get
    {
        int change = 0;
        if (Hotkeys.IncreaseHeightStep.IsDownRepeated()) change++;
        if (Hotkeys.DecreaseHeightStep.IsDownRepeated()) change--;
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
        EditorMode setMode = (EditorMode)(-1);
        if (Hotkeys.SwitchToHeightMode.IsDown()) setMode = EditorMode.Height;
        if (Hotkeys.SwitchToPrefabMode.IsDown()) setMode = EditorMode.Prefab;
        if (Hotkeys.SwitchToImmersiveMode.IsDown()) setMode = EditorMode.Immersive;

        if (setMode >= 0)
        {
            if (UsefulFunctions.IsUIInputSelected())
                mode = setMode;
        }
    }
    
    public static void SetBrush(ref SelectionDrag brush)
    {
        SelectionDrag setBrush = (SelectionDrag)(-1);
        if (Hotkeys.SwitchToBrush.IsDown()) setBrush = SelectionDrag.Brush;
        if (Hotkeys.SwitchToInvertBrush.IsDown()) setBrush = SelectionDrag.InvertBrush;
        if (Hotkeys.SwitchToFillRect.IsDown()) setBrush = SelectionDrag.FillRect;
        if (Hotkeys.SwitchToOutlineRect.IsDown()) setBrush = SelectionDrag.OutlineRect;
        if (Hotkeys.SwitchToFillCircle.IsDown()) setBrush = SelectionDrag.FillCircle;
        if (Hotkeys.SwitchToOutlineCircle.IsDown()) setBrush = SelectionDrag.OutlineCircle;
        if (Hotkeys.SwitchToLine.IsDown()) setBrush = SelectionDrag.Line;
        if (Hotkeys.SwitchToFloodFill.IsDown()) setBrush = SelectionDrag.FloodFill;

        if (setBrush >= 0)
        {
            if (UsefulFunctions.IsUIInputSelected())
                brush = setBrush;
        }
    }
}