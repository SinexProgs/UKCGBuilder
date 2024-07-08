using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldIntegerValidator : MonoBehaviour
{
    public InputField inputField;
    [Space]
    public bool clampMin = false;
    public int min = 0;
    
    public bool clampMax = false;
    public int max = 0;

    private void ValidateText(string text)
    {
        if (text.EndsWith('-')) return;
        int intResult = 0;
        int.TryParse(text, out intResult);
        if      (clampMin && intResult < min) intResult = min;
        else if (clampMax && intResult > max) intResult = max;
        inputField.SetTextWithoutNotify(intResult.ToString());
        inputField.ForceLabelUpdate();
    }

    private void ValidateTextEnd(string text)
    {
        int intResult = 0;
        int.TryParse(text, out intResult);
        if      (clampMin && intResult < min) intResult = min;
        else if (clampMax && intResult > max) intResult = max;
        inputField.SetTextWithoutNotify(intResult.ToString());
        inputField.ForceLabelUpdate();
    }
    
    private void Awake()
    {
        inputField ??= GetComponent<InputField>();
        inputField.onValueChanged.AddListener(ValidateText);
        inputField.onEndEdit.AddListener(ValidateTextEnd);
    }

    private void OnDestroy()
    {
        inputField.onValueChanged.RemoveListener(ValidateText);
        inputField.onEndEdit.RemoveListener(ValidateTextEnd);
    }
}
