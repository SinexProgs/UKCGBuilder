using System.Collections;
using System.Collections.Generic;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;

public class HotkeyKeysText : MonoBehaviour
{
    public Text text;
    public Hotkey hotkey;
    public TriggerableLayoutRebuild rebuildTrigger;

    private RectTransform parent;
    
    void OnValidate()
    {
        if (!text) text = GetComponent<Text>();
        if (!rebuildTrigger) rebuildTrigger = GetComponentInParent<TriggerableLayoutRebuild>();
    }
    
    void Awake()
    {
        parent = (RectTransform)transform.parent;
        SettingsManager.onControlsLoaded.AddListener(UpdateText);
    }
    
    void UpdateText()
    {
        text.text = hotkey.GetBinding().keys.GetCombinationString();
        rebuildTrigger?.MarkForRebuild();
    }
}
