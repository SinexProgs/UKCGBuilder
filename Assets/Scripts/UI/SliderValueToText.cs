using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public class SliderValueToText : MonoBehaviour
{
    public Text text;
    [Space]
    public float preAdd;
    public float multiply = 1f;
    public float postAdd;
    public string format;

    private Slider slider;
    private SliderRound sliderRound;

    void Awake()
    {
        slider = GetComponent<Slider>();

        if (slider)
        {
            slider.onValueChanged.AddListener(Process);
            Process(slider.value);
        }
        else
        {
            sliderRound = GetComponent<SliderRound>();
            Process(sliderRound.value);
            if (sliderRound)
                sliderRound.onValueChanged.AddListener(Process);
        }
    }

    void OnDestroy()
    {
        if (slider)
            slider.onValueChanged.RemoveListener(Process);
        else if (sliderRound)
        {
            sliderRound.onValueChanged.RemoveListener(Process);
        }
    }

    public void Process(float value)
    {
        float val = value + preAdd;
        val *= multiply;
        val += postAdd;
        text.text = val.ToString(format);
    }
}
