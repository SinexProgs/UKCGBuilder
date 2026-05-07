using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BindingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button button;
    public Image image;
    public Text label;
    public LoadingTextDots dots;
    
    private UIBindingLine parentLine;
    private int keyNum;

    private bool disableForAFrame = false;
    
    public RectTransform rectTransform { get; private set; }

    private void Awake()
    {
        rectTransform = (RectTransform)transform;
    }

    public void SetBindLine(UIBindingLine line, int keyNum)
    {
        parentLine = line;
        this.keyNum = keyNum;
    }

    void Update()
    {
        if (isOver && parentLine && Input.GetKeyDown(KeyCode.Backspace))
        {
            parentLine.ClearKey(keyNum);
        }

        if (disableForAFrame)
        {
            if (button.interactable)
                button.interactable = false;
            else
            {
                button.interactable = true;
                disableForAFrame = false;
            }
        }
    }
    
    public void DisableForAFrame() => disableForAFrame = true;

    private bool isOver = false;
    
    public void OnPointerEnter(PointerEventData eventData)
    {
        isOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isOver = false;
    }
}
