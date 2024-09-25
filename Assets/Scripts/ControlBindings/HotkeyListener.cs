using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HotkeyListener : MonoBehaviour
{
    public Dictionary<Binding, UnityEvent> listenedHotkeys = new Dictionary<Binding, UnityEvent>();

    public static HotkeyListener instance;
    
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (Input.anyKeyDown && !Hotkeys.MuteAllControls)
        {
            foreach (var hotkey in listenedHotkeys)
            {
                if (hotkey.Key.IsDown()) hotkey.Value.Invoke();
            }
        }
    }

    public static void AddHotkey(Hotkeys.Hotkey hotkey, UnityAction action) => AddHotkey(Hotkeys.GetHotkey(hotkey), action);
    public static void AddHotkey(Binding bind, UnityAction action)
    {
        var h = instance;
        if (h.listenedHotkeys.TryGetValue(bind, out UnityEvent e))
        {
            e.AddListener(action);
        }
        else
        {
            UnityEvent newE = new UnityEvent();
            newE.AddListener(action);
            h.listenedHotkeys.Add(bind, newE);
        }
    }

    public static void RemoveHotkey(Hotkeys.Hotkey hotkey) => RemoveHotkey(Hotkeys.GetHotkey(hotkey));
    public static void RemoveHotkey(Binding bind)
    {
        instance.listenedHotkeys.Remove(bind);
    }

    public static void RemoveListener(Hotkeys.Hotkey hotkey, UnityAction action) =>
        RemoveListener(Hotkeys.GetHotkey(hotkey), action);
    public static void RemoveListener(Binding bind, UnityAction action)
    {
        var h = instance;
        if (h.listenedHotkeys.TryGetValue(bind, out UnityEvent e))
        {
            e.RemoveListener(action);
        }
    }
}