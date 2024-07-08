using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldVector2IntGroup : MonoBehaviour
{
    public InputField xField;
    public InputField yField;
    
    public Vector2Int value
    {
        get => GetValue();
        set => SetValue(value);
    }

    public UnityEvent<Vector2Int> onValueChanged;

    void Start()
    {
        xField.onValueChanged.AddListener(OnFieldChanged);
        yField.onValueChanged.AddListener(OnFieldChanged);
    }

    public Vector2Int GetValue()
    {
        int.TryParse(xField.text, out int x);
        int.TryParse(yField.text, out int y);
        return new Vector2Int(x, y);
    }

    public void SetValue(Vector2Int value)
    {
        xField.SetTextWithoutNotify(value.x.ToString());
        xField.ForceLabelUpdate();
        yField.SetTextWithoutNotify(value.y.ToString());
        yField.ForceLabelUpdate();
    }
    
    void OnFieldChanged(string text) => onValueChanged.Invoke(GetValue());
}
