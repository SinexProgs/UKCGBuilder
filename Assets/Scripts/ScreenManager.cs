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
    public GameObject webGLButtons;
    public GameObject webGLEnterFullscreenButton;
    public GameObject webGLExitFullscreenButton;

    void Start()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        fullScreenButtons.SetActive(false);
        windowedButtons.SetActive(false);
        minimizeButton.SetActive(false);
        
        webGLButtons.SetActive(true);
        #else
        webGLButtons.SetActive(false);
        webGLEnterFullscreenButton.SetActive(false);
        webGLExitFullscreenButton.SetActive(false);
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
#if UNITY_WEBGL && !UNITY_EDITOR
        webGLEnterFullscreenButton.SetActive(!fullscreen);
        webGLExitFullscreenButton.SetActive(fullscreen);
#else
        fullScreenButtons.SetActive(fullscreen);
        windowedButtons.SetActive(!fullscreen);
#endif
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
#if UNITY_WEBGL && !UNITY_EDITOR
        SetFullscreenWebGL(full);
#else
        SetFullscreenDesktop(full);
#endif
    }

    private void SetFullscreenDesktop(bool full)
    {
        var settings = SettingsManager.settings;
        settings.fullscreen = full;
        UpdateState(settings);
    }
    
    
#if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void SetFullscreenWebGL(bool fullscreen);
#endif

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
