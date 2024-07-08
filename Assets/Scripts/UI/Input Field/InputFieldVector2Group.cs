using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldVector2Group : MonoBehaviour
{
    public InputField xField;
    public InputField yField;
    
    public Vector2 value
    {
        get => GetValue();
        set => SetValue(value);
    }

    public UnityEvent<Vector2> onValueChanged;

    static CultureInfo stringFormat = CultureInfo.GetCultureInfo("en-GB");
    static NumberStyles numberStyle = NumberStyles.Float | NumberStyles.AllowThousands;
    
    void Start()
    {
        xField.onValueChanged.AddListener(OnFieldChanged);
        yField.onValueChanged.AddListener(OnFieldChanged);
    }

    public Vector2 GetValue()
    {
        float.TryParse(xField.text, numberStyle, stringFormat, out float x);
        float.TryParse(yField.text, numberStyle, stringFormat, out float y);
        return new Vector2(x, y);
    }

    public void SetValue(Vector2 value)
    {
        xField.SetTextWithoutNotify(value.x.ToString(stringFormat));
        xField.ForceLabelUpdate();
        yField.SetTextWithoutNotify(value.y.ToString(stringFormat));
        yField.ForceLabelUpdate();
    }
    
    void OnFieldChanged(string text) => onValueChanged.Invoke(GetValue());
}
