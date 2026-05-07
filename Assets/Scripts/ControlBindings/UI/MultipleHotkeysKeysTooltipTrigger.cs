using System;
using System.Linq;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class MultipleHotkeysKeysTooltipTrigger : MonoBehaviour
{
    public TooltipTrigger tooltipTrigger;
    public Hotkey[] hotkeys;
    public HotkeyTextParams[] hotkeysAndParams;
    
    private string originalText;

    void OnValidate()
    {
        Debug.Log(gameObject.name + ": OnValidate"); 
        if (!tooltipTrigger) tooltipTrigger = GetComponent<TooltipTrigger>();
        if (hotkeysAndParams == null || hotkeysAndParams.Length != hotkeys.Length)
        {
            hotkeysAndParams = hotkeys.Select(x => 
                new HotkeyTextParams
                {
                    hotkey = x,
                    color = "#808080",
                    slash = false
                }).ToArray();
        }
    }
    
    void Awake()
    {
        originalText = tooltipTrigger.text;
        SettingsManager.onControlsLoaded.AddListener(UpdateText);
        UpdateText();
    }

    void UpdateText()
    {
        object[] combinationStrings = new object[hotkeysAndParams.Length];
        for (int i = 0; i < hotkeysAndParams.Length; i++)
        {
            combinationStrings[i] = hotkeysAndParams[i].GetCombinationString();
        }
        tooltipTrigger.text = string.Format(originalText, combinationStrings);
    }
}