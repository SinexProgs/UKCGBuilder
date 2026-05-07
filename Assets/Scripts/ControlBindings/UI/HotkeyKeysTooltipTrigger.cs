using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class HotkeyKeysTooltipTrigger : MonoBehaviour
{
    public TooltipTrigger tooltipTrigger;
    public Hotkey hotkey;
    public HotkeyTextParams hotkeyAndParams;
    
    private string originalText;

    void OnValidate()
    {
        Debug.Log(gameObject.name + ": OnValidate");
        if (!tooltipTrigger) tooltipTrigger = GetComponent<TooltipTrigger>();
        hotkeyAndParams = new HotkeyTextParams
        {
            hotkey = hotkey,
            color = "#808080",
            slash = false
        };
    }
    
    void Awake()
    {
        originalText = tooltipTrigger.text;
        SettingsManager.onControlsLoaded.AddListener(UpdateText);
        UpdateText();
    }

    void UpdateText()
    {
        tooltipTrigger.text = string.Format(originalText, hotkeyAndParams.GetCombinationString());
    }
}