using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using HotkeyEnum;

public class InfoWindow : WindowBase
{
    [Space]
    public Button closeButton;

    protected override void Start()
    {
        base.Start();
        closeButton.onClick.AddListener(Close);
    }

    public void OpenURL(string url) => Application.OpenURL(url);
}
