using System;
using System.Text.RegularExpressions;
using UnityEngine;

public class UIControlsBuilder : MonoBehaviour
{
    public UIBindingLine template;
    [SerializeField] private BindInfo[] bindInfos;

    [UnityEngine.ContextMenu("Auto-fill Bind Infos")]
    void AutoFillInfos()
    {
        const Hotkeys.Hotkey lastHotkey = Hotkeys.Hotkey.OpenHelp;
        bindInfos = new BindInfo[(int)lastHotkey + 1];
        for (Hotkeys.Hotkey i = Hotkeys.Hotkey.CreateNew; i <= lastHotkey; i++)
        {
            string hotkeyName = Regex.Replace(i.ToString(), "([a-z])([A-Z])", "$1 $2");
            bindInfos[(int)i] = new BindInfo { hotkey = i, name = hotkeyName };
        }
    }

    void Awake()
    {
        foreach (var bind in bindInfos)
        {
            var line = Instantiate(template, transform.parent);
            line.SetBinding(Hotkeys.GetHotkey(bind.hotkey), bind.name);
            line.gameObject.name = bind.hotkey.ToString() + "BindText";
        }
        Destroy(template.gameObject);
        Destroy(gameObject);
    }
    
    [Serializable]
    private struct BindInfo
    {
        public string name;
        public Hotkeys.Hotkey hotkey;
    }
}