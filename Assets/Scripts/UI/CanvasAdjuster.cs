using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CanvasAdjuster : MonoBehaviour
{
    public Canvas canvas;

    private const float refHeight = 1080f;
    private int prevHeight = -1;
    private UIScalingMode prevScalingMode = UIScalingMode.None;
    private float prevScalingFactor = 1f;

    void Start()
    {
        SettingsManager.onSettingsLoaded.AddListener(UpdateScale);
        UpdateScale();
    }
    
    void LateUpdate()
    {
        var settings = SettingsManager.settings;
        if (Screen.height != prevHeight || settings.uiScalingMode != prevScalingMode || settings.uiScalingFactor != prevScalingFactor)
        {
            prevHeight = Screen.height;
            prevScalingMode = settings.uiScalingMode;
            prevScalingFactor = settings.uiScalingFactor;
            UpdateScale(settings);
        }
    }

    void UpdateScale(SettingsContainer settings)
    {
        var scaling = settings.uiScalingMode;
        float scale = settings.uiScalingFactor;
        bool scaleBig = (scaling & UIScalingMode.IfBigger) == UIScalingMode.IfBigger;
        bool scaleSmall = (scaling & UIScalingMode.IfSmaller) == UIScalingMode.IfSmaller;
        if ((Screen.height > refHeight && scaleBig) || (Screen.height < refHeight && scaleSmall))
            scale *= Screen.height / refHeight;
        canvas.scaleFactor = scale;
    }
    void UpdateScale()
    {
        UpdateScale(SettingsManager.settings);
    }
}

[Flags]
public enum UIScalingMode : byte
{
    None = 0,
    IfBigger = 1,
    IfSmaller = 2
}