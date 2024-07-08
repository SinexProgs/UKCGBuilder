using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class InputFieldVector3IntGroup : MonoBehaviour
{
    public InputField xField;
    public InputField yField;
    public InputField zField;
    
    public Vector3Int value
    {
        get => GetValue();
        set => SetValue(value);
    }

    public UnityEvent<Vector3Int> onValueChanged;

    void Start()
    {
        xField.onValueChanged.AddListener(OnFieldChanged);
        yField.onValueChanged.AddListener(OnFieldChanged);
        zField.onValueChanged.AddListener(OnFieldChanged);
    }

    public Vector3Int GetValue()
    {
        int.TryParse(xField.text, out int x);
        int.TryParse(yField.text, out int y);
        int.TryParse(zField.text, out int z);
        return new Vector3Int(x, y, z);
    }

    public void SetValue(Vector3Int value)
    {
        xField.SetTextWithoutNotify(value.x.ToString());
        xField.ForceLabelUpdate();
        yField.SetTextWithoutNotify(value.y.ToString());
        yField.ForceLabelUpdate();
        zField.SetTextWithoutNotify(value.z.ToString());
        zField.ForceLabelUpdate();
    }

    void OnFieldChanged(string text) => onValueChanged.Invoke(GetValue());
}
