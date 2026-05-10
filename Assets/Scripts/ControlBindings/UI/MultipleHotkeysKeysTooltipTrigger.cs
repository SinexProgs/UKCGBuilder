using System;
using System.Linq;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI.Extensions;

public class MultipleHotkeysKeysTooltipTrigger : MonoBehaviour
{
    public TooltipTrigger tooltipTrigger;
    public HotkeyTextParams[] hotkeysAndParams;
    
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
        object[] combinationStrings = new object[hotkeysAndParams.Length];
        for (int i = 0; i < hotkeysAndParams.Length; i++)
        {
            combinationStrings[i] = hotkeysAndParams[i].GetCombinationString();
        }
        tooltipTrigger.text = string.Format(originalText, combinationStrings);
    }
}