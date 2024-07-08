using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorPickerWindow : MonoBehaviour
{
    public Slider hueSlider;
    public HSVRect hsvRect;
    public Slider redSlider;
    public Slider greenSlider;
    public Slider blueSlider;
    public Image redBG;
    public Image greenBG;
    public Image blueBG;
    public Image preview;
    [Space]
    public CanvasGroup blockGroup;

    public static ColorPickerWindow instance;

    private ColorPickerTrigger lastTrigger;
    private Color currentCol;
    private Color prevCol;

    private SliderValueToText redText;
    private SliderValueToText greenText;
    private SliderValueToText blueText;

    void Awake()
    {
        instance = this;

        redText = redSlider.GetComponentInChildren<SliderValueToText>();
        greenText = greenSlider.GetComponentInChildren<SliderValueToText>();
        blueText = blueSlider.GetComponentInChildren<SliderValueToText>();

        hueSlider.onValueChanged.AddListener(HueChanged);
        hsvRect.onValuesChanged.AddListener(HSVBoxChanged);
        redSlider.onValueChanged.AddListener(r => RGBChanged(0, r));
        greenSlider.onValueChanged.AddListener(g => RGBChanged(1, g));
        blueSlider.onValueChanged.AddListener(b => RGBChanged(2, b));

        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        blockGroup.interactable = false;
    }
    void OnDisable()
    {
        blockGroup.interactable = true;
    }

    void LateUpdate()
    {
        /*if (currentCol != prevCol)
        {
            prevCol = currentCol;
            UpdateAll();
        }*/
    }

    void HueChanged(float h)
    {
        currentCol = Color.HSVToRGB(h, hsvRect.saturation, hsvRect.brightness);
        hsvRect.SetHue(h);
        redSlider.SetValueWithoutNotify(currentCol.r * 255f);
        greenSlider.SetValueWithoutNotify(currentCol.g * 255f);
        blueSlider.SetValueWithoutNotify(currentCol.b * 255f);
        UpdateColorPreviews();
    }
    void HSVBoxChanged(float s, float v)
    {
        currentCol = Color.HSVToRGB(hueSlider.value, s, v);
        redSlider.SetValueWithoutNotify(currentCol.r * 255f);
        greenSlider.SetValueWithoutNotify(currentCol.g * 255f);
        blueSlider.SetValueWithoutNotify(currentCol.b * 255f);
        UpdateColorPreviews();
    }
    void RGBChanged(int channel, float value)
    {
        currentCol[channel] = value / 255f;
        Color.RGBToHSV(currentCol, out float h, out float s, out float v);
        hueSlider.SetValueWithoutNotify(h);
        hsvRect.SetHue(h);
        hsvRect.SetValuesWithoutNotify(s, v);
        UpdateColorPreviews();
    }

    void UpdateAll()
    {
        float h, s, v;
        Color.RGBToHSV(currentCol, out h, out s, out v);
        hueSlider.SetValueWithoutNotify(h);
        hsvRect.SetHue(h);
        hsvRect.SetValuesWithoutNotify(s, v);
        redSlider.SetValueWithoutNotify(currentCol.r * 255f);
        greenSlider.SetValueWithoutNotify(currentCol.g * 255f);
        blueSlider.SetValueWithoutNotify(currentCol.b * 255f);
        UpdateColorPreviews();
    }

    void UpdateColorPreviews()
    {
        redText.Process(redSlider.value);
        greenText.Process(greenSlider.value);
        blueText.Process(blueSlider.value);
        redBG.color = currentCol;
        greenBG.color = currentCol;
        blueBG.color = currentCol;
        preview.color = currentCol;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }
    public void Apply()
    {
        lastTrigger.value = currentCol;
    }
    public void ApplyAndClose()
    {
        Apply();
        Close();
    }

    public void OpenPicker(ColorPickerTrigger trigger)
    {
        gameObject.SetActive(true);
        lastTrigger = trigger;
        currentCol = trigger.value;
        UpdateAll();
    }
}
