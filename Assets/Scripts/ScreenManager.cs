using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    public GameObject fullScreenButtons;
    public GameObject windowedButtons;
    public GameObject minimizeButton;

    void Start()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        fullScreenButtons.SetActive(false);
        windowedButtons.SetActive(false);
        minimizeButton.SetActive(false);
        gameObject.SetActive(false);
        #else
        SettingsManager.onSettingsLoaded.AddListener(UpdateState);
        UpdateState();
        #endif
    }

    private bool prevFullscreen = true;
    void Update()
    {
        bool fullscreen = Screen.fullScreen;
        if (prevFullscreen != fullscreen)
        {
            prevFullscreen = fullscreen;
            SettingsManager.settings.fullscreen = fullscreen;
            SyncButtons(fullscreen);
        }
    }

    private void SyncButtons() => SyncButtons(Screen.fullScreen);
    private void SyncButtons(bool fullscreen)
    {
        fullScreenButtons.SetActive(fullscreen);
        windowedButtons.SetActive(!fullscreen);
    }
    public void UpdateState(SettingsContainer settings)
    {
        if (settings.fullscreen)
            Screen.SetResolution(settings.resolution.x, settings.resolution.y, true);
        else
            Screen.fullScreen = false;
        SyncButtons(settings.fullscreen);
    }
    public void UpdateState()
    {
        UpdateState(SettingsManager.settings);
    }
	
	public void SetFullscreen(bool full)
	{
		var settings = SettingsManager.settings;
		settings.fullscreen = full;
        UpdateState(settings);
	}

    #if PLATFORM_STANDALONE_WIN
    [DllImport("user32.dll")]
    private static extern bool ShowWindow(IntPtr hwnd, int nCmdShow);
    [DllImport("user32.dll")]
    private static extern IntPtr GetActiveWindow();    
    
    public void Minimize()
    {
        ShowWindow(GetActiveWindow(), 2);
    }
    #else
    void Awake()
    {
        minimizeButton.SetActive(false);
    }
    
    public void Minimize()
    {
        Debug.LogWarning("Minimizing window is not supported on non-Windows platforms.");
    }
    #endif
}
