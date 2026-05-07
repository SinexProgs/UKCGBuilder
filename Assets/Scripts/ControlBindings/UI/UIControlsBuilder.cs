using System;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using HotkeyEnum;
using UnityEngine.UI;

public class UIControlsBuilder : MonoBehaviour
{
    public UIBindingLine template;
    public Text header;
    public GameObject space;
    
    void Awake()
    {
        int oddCounter = 0;
        for (Hotkey i = Hotkey.None + 1; i < Hotkey.Length; i++)
        {
            string headerValue = i.GetHeader();
            if (headerValue != null)
            {
                oddCounter = 0;
                for (int j = 0; j < headerValue.Length; j++)
                {
                    if (headerValue[j] == '\n')
                    {
                        Instantiate(space, transform.parent);
                        continue;
                    }

                    int start = j;
                    int end = headerValue.Length;
                    for (j += 1; j < headerValue.Length; j++)
                    {
                        if (headerValue[j] != '\n') continue;
                        
                        end = j;
                        j--;
                        break;
                    }
                    
                    string headerText = headerValue.Substring(start, end - start);
                    
                    Text headerInstance = Instantiate(header, transform.parent);
                    headerInstance.text = $"=== {headerText.ToUpper()} ===";
                }
            }
            UIBindingLine line = Instantiate(template, transform.parent);
            Binding binding = i.GetBinding();
            line.SetBinding(binding, binding.name, (oddCounter++) % 2 == 1);
            line.gameObject.name = i + "BindText";
        }
        Destroy(template.gameObject);
        Destroy(header.gameObject);
        Destroy(space);
        Destroy(gameObject);
    }
}