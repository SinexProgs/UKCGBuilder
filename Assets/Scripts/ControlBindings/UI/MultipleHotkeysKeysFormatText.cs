using System;
using System.Linq;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

public class MultipleHotkeysKeysFormatText : MonoBehaviour
{
    public Text text;
    public HotkeyTextParams[] hotkeysAndParams;
    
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
        object[] combinationStrings = new object[hotkeysAndParams.Length];
        for (int i = 0; i < hotkeysAndParams.Length; i++)
        {
            combinationStrings[i] = hotkeysAndParams[i].GetCombinationString();
        }
        text.text = string.Format(originalText, combinationStrings);
    }
}