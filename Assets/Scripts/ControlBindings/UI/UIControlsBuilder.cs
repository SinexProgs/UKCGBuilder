using System;
using System.Reflection;
using System.Text.RegularExpressions;
using UnityEngine;
using HotkeyEnum;
using UnityEngine.UI;

public class UIControlsBuilder : MonoBehaviour
{
    public UIBindingLine template;
    public UIBindingHeader header;
    public GameObject space;
    public UIBindingGroup headerSubContainer;
    
    void Awake()
    {
        int oddCounter = 0;
        Transform lastContainer = transform.parent;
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
                        Instantiate(space, lastContainer);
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
                    
                    UIBindingHeader headerInstance = Instantiate(header, transform.parent);
                    headerInstance.text.text = $"=== {headerText.ToUpper()} ===";
                    /*UIBindingGroup groupInstance = Instantiate(headerSubContainer, transform.parent);
                    lastContainer = groupInstance.transform;
                    headerInstance.SetGroup(groupInstance);*/
                }
            }
            UIBindingLine line = Instantiate(template, lastContainer);
            Binding binding = i.GetBinding();
            line.SetBinding(binding, binding.name, (oddCounter++) % 2 == 1);
            line.gameObject.name = i + "BindText";
        }
        Destroy(template.gameObject);
        Destroy(header.gameObject);
        Destroy(space);
        Destroy(headerSubContainer.gameObject);
        Destroy(gameObject);
    }
}