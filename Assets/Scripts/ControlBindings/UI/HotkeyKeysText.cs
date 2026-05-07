using System.Collections;
using System.Collections.Generic;
using HotkeyEnum;
using UnityEngine;
using UnityEngine.UI;

public class HotkeyKeysText : MonoBehaviour
{
    public Text text;
    public Hotkey hotkey;
    public HotkeyTextParams hotkeyAndParams;
    public TriggerableLayoutRebuild rebuildTrigger;

    private RectTransform parent;
    
    void OnValidate()
    {
        Debug.Log(gameObject.name + ": OnValidate");
        if (!text) text = GetComponent<Text>();
        if (!rebuildTrigger) rebuildTrigger = GetComponentInParent<TriggerableLayoutRebuild>();
        hotkeyAndParams = new HotkeyTextParams
        {
            hotkey = hotkey,
            color = "#808080",
            slash = false
        };
    }
    
    void Awake()
    {
        parent = (RectTransform)transform.parent;
        SettingsManager.onControlsLoaded.AddListener(UpdateText);
    }
    
    void UpdateText()
    {
        text.text = hotkeyAndParams.GetCombinationString();
        rebuildTrigger?.MarkForRebuild();
    }
}
