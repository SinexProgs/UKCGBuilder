using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderValueRounding : MonoBehaviour
{
    [Min(0)]public float precision = 2;
    public UnityEvent<float> onValueProcessed = new UnityEvent<float>();

    private Slider slider;

    void Awake()
    {
        slider = GetComponent<Slider>();
        slider.onValueChanged.AddListener(Process);
    }

    void OnDestroy()
    {
        slider.onValueChanged.RemoveListener(Process);
    }

    void Process(float value)
    {
        float val = Mathf.Round(value * precision) / precision;
        slider.value = val;
        onValueProcessed.Invoke(val);
    }
}
