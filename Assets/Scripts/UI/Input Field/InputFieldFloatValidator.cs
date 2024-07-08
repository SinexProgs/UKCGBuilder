using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldFloatValidator : MonoBehaviour
{
    public InputField inputField;
    [Space]
    public bool clampMin = false;
    public float min = 0;
    
    public bool clampMax = false;
    public float max = 0;

    static CultureInfo stringFormat = CultureInfo.GetCultureInfo("en-GB");
    static NumberStyles numberStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    
    private void ValidateText(string text)
    {
        text.Replace(',', '.');
        if (text.EndsWith('.') || text.EndsWith('-')) return;
        float floatResult = 0;
        float.TryParse(text, numberStyle, stringFormat, out floatResult);
        if      (clampMin && floatResult < min) floatResult = min;
        else if (clampMax && floatResult > max) floatResult = max;
        inputField.SetTextWithoutNotify(floatResult.ToString(stringFormat));
        inputField.ForceLabelUpdate();
    }
    private void ValidateTextEnd(string text)
    {
        text.Replace(',', '.');
        float floatResult = 0;
        float.TryParse(text, numberStyle, stringFormat, out floatResult);
        if      (clampMin && floatResult < min) floatResult = min;
        else if (clampMax && floatResult > max) floatResult = max;
        inputField.SetTextWithoutNotify(floatResult.ToString(stringFormat));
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
