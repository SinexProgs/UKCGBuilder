using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class ColorPickerTrigger : MonoBehaviour
{
    public Button button;
    public Image graphic;
    public Color value { get => m_Value; set { if (value == m_Value) return; m_Value = value; ColorChanged(value); } }
    [Space, SerializeField]
    private Color m_Value;
    [Space]
    public UnityEvent<Color> onValueChanged = new UnityEvent<Color>();

    void Awake()
    {
        button.onClick.AddListener(OpenColorPicker);
        UpdateColorGraphic(value);
    }

    void OnDestroy()
    {
        button.onClick.RemoveListener(OpenColorPicker);
    }

    void ColorChanged(Color color)
    {
        UpdateColorGraphic(color);
        onValueChanged.Invoke(color);
    }

    public void SetColorWithoutNotify(Color color)
    {
        m_Value = color;
        UpdateColorGraphic(color);
    }

    void UpdateColorGraphic(Color color)
    {
        graphic.color = color;
    }

    public void OpenColorPicker()
    {
        ColorPickerWindow.instance.OpenPicker(this);
    }
}
