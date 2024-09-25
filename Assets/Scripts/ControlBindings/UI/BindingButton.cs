using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BindingButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button button;
    public Text label;
    
    private UIBindingLine parentLine;
    private int keyNum;
    
    public void SetBindLine(UIBindingLine line, int keyNum)
    {
        parentLine = line;
        this.keyNum = keyNum;
    }

    void Update()
    {
        if (isOver && Input.GetKeyDown(KeyCode.Backspace))
        {
            parentLine.ClearKey(keyNum);
        }
    }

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
