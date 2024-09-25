using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InfoWindow : MonoBehaviour
{
    public Button closeButton;
    [Space]
    public Hotkeys.Hotkey toggleKey;

    void Start()
    {
        gameObject.SetActive(false);
        closeButton.onClick.AddListener(Close);
        if (toggleKey != Hotkeys.Hotkey.None) HotkeyListener.AddHotkey(toggleKey, Toggle);
    }

    public void OpenURL(string url) => Application.OpenURL(url);

    public void Open() => gameObject.SetActive(true);
    public void Close() => gameObject.SetActive(false);
    public void Toggle() => gameObject.SetActive(!gameObject.activeSelf);
}
