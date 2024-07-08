using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SetTextToVersion : MonoBehaviour
{
    public Text textUI;
    [Space]
    public string prefix;
    public string postfix;
    
    void Start()
    {
        textUI.text = string.Concat(prefix, Application.version, postfix);
    }
}
