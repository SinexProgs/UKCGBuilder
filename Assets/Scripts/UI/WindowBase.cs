using HotkeyEnum;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public abstract class WindowBase : MonoBehaviour
{
    [Header("Window Settings")]
    [FormerlySerializedAs("toggleKey")] public Hotkey hotkey;
    public bool dontCloseOnHotkey;
    public bool deactivateOnStart = true;

    protected virtual void Start()
    {
        gameObject.SetActive(!deactivateOnStart);
        if (hotkey != Hotkey.None) HotkeyListener.AddHotkey(hotkey, dontCloseOnHotkey ? Open : Toggle);
    }

    public virtual void Open() => gameObject.SetActive(true);
    public virtual void Close() => gameObject.SetActive(false);
    public virtual void Toggle()
    {
        if (gameObject.activeSelf)
            Close();
        else
            Open();
    }
}