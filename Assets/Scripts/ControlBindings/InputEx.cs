using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.LowLevel;
using UnityEngine.PlayerLoop;

public static class InputEx
{
    #region Subsystem Registration
    private class InputExUpdate { }
    
    [RuntimeInitializeOnLoadMethod]
    private static void InitSubsystem()
    {
        var defaultLoop = PlayerLoop.GetDefaultPlayerLoop();

        var inputExUpdate = new PlayerLoopSystem
        {
            subSystemList = null,
            updateDelegate = InputUpdate,
            type = typeof(InputExUpdate)
        };
        
        var loopWithInputExUpdate = InsertSystemAfter<EarlyUpdate>(in defaultLoop, inputExUpdate);
        PlayerLoop.SetPlayerLoop(loopWithInputExUpdate);
    }
    
    private static PlayerLoopSystem InsertSystemAfter<T>(in PlayerLoopSystem loopSystem, PlayerLoopSystem newSystem) where T : struct
    {
        PlayerLoopSystem newPlayerLoop = new()
        {
            loopConditionFunction = loopSystem.loopConditionFunction,
            type = loopSystem.type,
            updateDelegate = loopSystem.updateDelegate,
            updateFunction = loopSystem.updateFunction
        };
        List<PlayerLoopSystem> newSubSystemList = new();

        if (loopSystem.subSystemList != null)
        {
            foreach (PlayerLoopSystem curSubsystem in loopSystem.subSystemList)
            {
                newSubSystemList.Add(curSubsystem);
                if (curSubsystem.type == typeof(T))
                {
                    newSubSystemList.Add(newSystem);
                }
            }
        }

        newPlayerLoop.subSystemList = newSubSystemList.ToArray();
        return newPlayerLoop;
    }
    #endregion

    public static bool AnyKey = false;
    public static bool AnyKeyDown = false;
    
    public const KeyCode MouseScrollUp = (KeyCode)(-1);
    public const KeyCode MouseScrollDown = (KeyCode)(-2);
    public const KeyCode MouseScrollLeft = (KeyCode)(-3);
    public const KeyCode MouseScrollRight = (KeyCode)(-4);

    private const int _exKeyCount = 4;
    private const float _mouseScrollDeadzone = 0.1f;
    
    private const int _exKeysDownIgnoreMask = 0b1111;
    
    private static int _prevKeysState = 0;
    private static int _curKeysState = 0;

    public static bool ReGetKey(KeyCode key, float deadzone = _mouseScrollDeadzone)
    {
        if (key >= 0) return Input.GetKey(key);
        switch (key)
        {
            case MouseScrollUp:
                return Input.mouseScrollDelta.y > deadzone;
            case MouseScrollDown:
                return Input.mouseScrollDelta.y < -deadzone;
            case MouseScrollLeft:
                return Input.mouseScrollDelta.x < -deadzone;
            case MouseScrollRight:
                return Input.mouseScrollDelta.x > deadzone;
        }

        return false;
    }
    public static bool GetKey(KeyCode key)
    {
        if (key >= 0) return Input.GetKey(key);
        
        if (key < (KeyCode)(-_exKeyCount)) return false;
        
        int position = -(int)key - 1;
        return (_curKeysState & (1 << position)) != 0;
    }
    public static bool GetKeyDown(KeyCode key)
    {
        if (key >= 0) return Input.GetKeyDown(key);
        
        if (key < (KeyCode)(-_exKeyCount)) return false;
        
        int downStates = _curKeysState & (~_prevKeysState | _exKeysDownIgnoreMask);
        int position = -(int)key - 1;
        return (downStates & (1 << position)) != 0;
    }
    public static bool GetKeyUp(KeyCode key)
    {
        if (key >= 0) return Input.GetKeyUp(key);
        
        if (key < (KeyCode)(-_exKeyCount)) return false;
        
        int upStates = ~_curKeysState & _prevKeysState;
        int position = -(int)key - 1;
        return (upStates & (1 << position)) != 0;
    }
    public static float GetKeyValue(KeyCode key)
    {
        if (key >= 0) return Input.GetKey(key) ? 1f : 0f;
        return GetExValue(key);
    }
    public static float GetKeyValueDown(KeyCode key)
    {
        if (key >= 0) return Input.GetKeyDown(key) ? 1f : 0f;
        return GetExValue(key);
    }

    private static float GetExValue(KeyCode key)
    {
        switch (key)
        {
            case MouseScrollUp:
                return Mathf.Max(Input.mouseScrollDelta.y, 0f);
            case MouseScrollDown:
                return Mathf.Max(-Input.mouseScrollDelta.y, 0f);
            case MouseScrollLeft:
                return Mathf.Max(-Input.mouseScrollDelta.x, 0f);
            case MouseScrollRight:
                return Mathf.Max(Input.mouseScrollDelta.x, 0f);
        }

        return 0f;
    }

    private static int GetExKeyState()
    {
        int state = 0;
        for (int i = 0; i < _exKeyCount; i++)
        {
            if (ReGetKey((KeyCode)(-i - 1)))
                state |= 1 << i;
        }
        return state;
    }
    
    private static void InputUpdate()
    {
        if (!Application.isPlaying) return;
        _prevKeysState = _curKeysState;
        _curKeysState = GetExKeyState();
        
        AnyKey = Input.anyKey || _curKeysState != 0;
        AnyKeyDown = Input.anyKeyDown || (_curKeysState & (~_prevKeysState | _exKeysDownIgnoreMask)) != 0;

        /*if (GetKeyDown(MouseScrollUp))    Debug.Log($"{GetKeyValue(MouseScrollUp):F3} Up");
        if (GetKeyDown(MouseScrollDown))  Debug.Log($"{GetKeyValue(MouseScrollDown):F3} Down");
        if (GetKeyDown(MouseScrollLeft))  Debug.Log($"{GetKeyValue(MouseScrollLeft):F3} Left");
        if (GetKeyDown(MouseScrollRight)) Debug.Log($"{GetKeyValue(MouseScrollRight):F3} Right");*/
    }
}