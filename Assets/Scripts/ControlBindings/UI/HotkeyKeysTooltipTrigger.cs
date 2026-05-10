using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class HotkeyKeysTooltipTrigger : MonoBehaviour
{
    public TooltipTrigger tooltipTrigger;
    public HotkeyTextParams hotkeyAndParams;
    
    private string originalText;

    void OnValidate()
    {
        if (!tooltipTrigger) tooltipTrigger = GetComponent<TooltipTrigger>();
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