using System;
using System.Linq;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class MultipleHotkeysKeysTooltipTrigger : MonoBehaviour
{
    public TooltipTrigger tooltipTrigger;
    public Hotkey[] hotkeys;
    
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
        object[] combinationStrings = new object[hotkeys.Length];
        for (int i = 0; i < hotkeys.Length; i++)
        {
            combinationStrings[i] = hotkeys[i].GetBinding().keys.GetCombinationString();
        }
        tooltipTrigger.text = string.Format(originalText, combinationStrings);
    }
}