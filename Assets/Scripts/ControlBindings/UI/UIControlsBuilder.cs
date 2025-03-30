using System;
using System.Text.RegularExpressions;
using UnityEngine;
using HotkeyEnum;

public class UIControlsBuilder : MonoBehaviour
{
    public UIBindingLine template;
    
    void Awake()
    {
        for (Hotkey i = Hotkey.CreateNew; i < Hotkey.Length; i++)
        {
            var     line    = Instantiate(template, transform.parent);
            Binding binding = i.GetBinding();
            line.SetBinding(binding, binding.name);
            line.gameObject.name = i + "BindText";
        }
        Destroy(template.gameObject);
        Destroy(gameObject);
    }
}