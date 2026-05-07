using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class HotkeyKeysFormatText : MonoBehaviour
{
    public Text text;
    public Hotkey hotkey;
    public HotkeyTextParams hotkeyAndParams;
    
    private string originalText;

    void OnValidate()
    {
        Debug.Log(gameObject.name + ": OnValidate");
        if (!text) text = GetComponent<Text>();
        hotkeyAndParams = new HotkeyTextParams
        {
            hotkey = hotkey,
            color = "#808080",
            slash = false
        };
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