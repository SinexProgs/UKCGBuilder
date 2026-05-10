using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class HotkeyKeysFormatText : MonoBehaviour
{
    public Text text;
    public HotkeyTextParams hotkeyAndParams;
    
    private string originalText;

    void OnValidate()
    {
        if (!text) text = GetComponent<Text>();
    }
    
    void Awake()
    {
        originalText = text.text;
        SettingsManager.onControlsLoaded.AddListener(UpdateText);
        UpdateText();
    }

    void UpdateText()
    {
        text.text = string.Format(originalText, hotkeyAndParams.GetCombinationString());
    }
}