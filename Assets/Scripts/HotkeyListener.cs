using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HotkeyListener : MonoBehaviour
{
    public Dictionary<ListenedHotkey, UnityEvent> listenedHotkeys = new Dictionary<ListenedHotkey, UnityEvent>();

    public static HotkeyListener instance;
    
    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            foreach (var hotkey in listenedHotkeys)
            {
                if (hotkey.Key.IsDown()) hotkey.Value.Invoke();
            }
        }
    }

    public static void AddHotkey(KeyCode keyCode, UnityAction action) => AddHotkey(new ListenedHotkey(keyCode), action);
    public static void AddHotkey(KeyCode key, KeyCode modKey, UnityAction action) => AddHotkey(new ListenedHotkey(key, modKey), action);
    public static void AddHotkey(KeyCode key1, KeyCode key2, KeyCode key3, UnityAction action) => AddHotkey(new ListenedHotkey(key1, key2, key3), action);
    public static void AddHotkey(ListenedHotkey hotkey, UnityAction action)
    {
        var h = instance;
        if (h.listenedHotkeys.TryGetValue(hotkey, out UnityEvent e))
        {
            e.AddListener(action);
        }
        else
        {
            UnityEvent newE = new UnityEvent();
            newE.AddListener(action);
            h.listenedHotkeys.Add(hotkey, newE);
        }
    }

    public static void RemoveHotkey(KeyCode keyCode) => RemoveHotkey(new ListenedHotkey(keyCode));
    public static void RemoveHotkey(KeyCode key, KeyCode modKey) => RemoveHotkey(new ListenedHotkey(key, modKey));
    public static void RemoveHotkey(KeyCode key1, KeyCode key2, KeyCode key3) => RemoveHotkey(new ListenedHotkey(key1, key2, key3));
    public static void RemoveHotkey(ListenedHotkey hotkey)
    {
        instance.listenedHotkeys.Remove(hotkey);
    }

    public static void RemoveListener(KeyCode keyCode, UnityAction action) =>
        RemoveListener(new ListenedHotkey(keyCode), action);
    public static void RemoveListener(KeyCode key, KeyCode modKey, UnityAction action) =>
        RemoveListener(new ListenedHotkey(key, modKey), action);
    public static void RemoveListener(KeyCode key1, KeyCode key2, KeyCode key3, UnityAction action) =>
        RemoveListener(new ListenedHotkey(key1, key2, key3), action);
    public static void RemoveListener(ListenedHotkey hotkey, UnityAction action)
    {
        var h = instance;
        if (h.listenedHotkeys.TryGetValue(hotkey, out UnityEvent e))
        {
            e.RemoveListener(action);
        }
    }
}

public struct ListenedHotkey
{
    public KeyCode key1;
    public KeyCode key2;
    public KeyCode key3;

    public ListenedHotkey(KeyCode key)
    {
        key1 = key;
        key2 = KeyCode.None;
        key3 = KeyCode.None;
    }
    public ListenedHotkey(KeyCode key, KeyCode modKey)
    {
        key1 = key;
        key2 = modKey;
        key3 = KeyCode.None;
    }
    public ListenedHotkey(KeyCode key1, KeyCode key2, KeyCode key3)
    {
        this.key1 = key1;
        this.key2 = key2;
        this.key3 = key3;
    }

    public bool IsDown()
    {
        return Input.GetKeyDown(key1) && (key2 == KeyCode.None || Input.GetKey(key2)) &&
               (key3 == KeyCode.None || Input.GetKey(key3));
    }
}