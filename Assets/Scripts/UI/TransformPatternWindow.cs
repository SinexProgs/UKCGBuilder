using System;
using UnityEngine;
using UnityEngine.UI;

public class TransformPatternWindow : MonoBehaviour
{
    public Button flipXButton, flipYButton;
    public Button rot90CWButton, rot90CCWButton, rot180Button;
    public Button mirXPButton, mirXNButton, mirYPButton, mirYNButton;
    public Button closeButton;

    public static TransformPatternWindow instance;

    void Awake()
    {
        instance = this;
    }
    
    void Start()
    {
        flipXButton.onClick.AddListener(PatternBuilder3D.instance.FlipX);
        flipYButton.onClick.AddListener(PatternBuilder3D.instance.FlipY);
        
        rot90CWButton.onClick.AddListener(PatternBuilder3D.instance.Rotate90CW);
        rot90CCWButton.onClick.AddListener(PatternBuilder3D.instance.Rotate90CCW);
        rot180Button.onClick.AddListener(PatternBuilder3D.instance.Rotate180);
        
        mirXPButton.onClick.AddListener(PatternBuilder3D.instance.MirrorXPos);
        mirXNButton.onClick.AddListener(PatternBuilder3D.instance.MirrorXNeg);
        mirYPButton.onClick.AddListener(PatternBuilder3D.instance.MirrorYPos);
        mirYNButton.onClick.AddListener(PatternBuilder3D.instance.MirrorYNeg);
        
        closeButton.onClick.AddListener(Close);
        
        HotkeyListener.AddHotkey(KeyCode.T, KeyCode.LeftControl, Toggle);
        
        //BigAxesNames.instance.SetShow(false, gameObject);
        gameObject.SetActive(false);
    }

    public void Open()
    {
        //BigAxesNames.instance.SetShow(true, gameObject);
        gameObject.SetActive(true);
        transform.SetSiblingIndex(1);
    }
    public void Close()
    {
        //BigAxesNames.instance.SetShow(false, gameObject);
        gameObject.SetActive(false);
    }

    public void Toggle()
    {
        if (gameObject.activeSelf) Close();
        else Open();
    }
}