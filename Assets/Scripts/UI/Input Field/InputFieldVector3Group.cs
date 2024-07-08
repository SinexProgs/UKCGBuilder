using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldVector3Group : MonoBehaviour
{
    public InputField xField;
    public InputField yField;
    public InputField zField;
    
    public Vector3 value
    {
        get => GetValue();
        set => SetValue(value);
    }

    public UnityEvent<Vector3> onValueChanged;
    
    static CultureInfo stringFormat = CultureInfo.GetCultureInfo("en-GB");
    static NumberStyles numberStyle = NumberStyles.Float | NumberStyles.AllowThousands;

    void Start()
    {
        xField.onValueChanged.AddListener(OnFieldChanged);
        yField.onValueChanged.AddListener(OnFieldChanged);
        zField.onValueChanged.AddListener(OnFieldChanged);
    }

    public Vector3 GetValue()
    {
        float.TryParse(xField.text, numberStyle, stringFormat, out float x);
        float.TryParse(yField.text, numberStyle, stringFormat, out float y);
        float.TryParse(zField.text, numberStyle, stringFormat, out float z);
        return new Vector3(x, y, z);
    }

    public void SetValue(Vector3 value)
    {
        xField.SetTextWithoutNotify(value.x.ToString(stringFormat));
        xField.ForceLabelUpdate();
        yField.SetTextWithoutNotify(value.y.ToString(stringFormat));
        yField.ForceLabelUpdate();
        zField.SetTextWithoutNotify(value.z.ToString(stringFormat));
        zField.ForceLabelUpdate();
    }

    void OnFieldChanged(string text) => onValueChanged.Invoke(GetValue());
}
