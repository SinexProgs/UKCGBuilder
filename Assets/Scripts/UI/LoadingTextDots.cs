using System;
using UnityEngine;
using UnityEngine.UI;

public class LoadingTextDots : MonoBehaviour
{
    public Text text;
    public int maxDots = 3;
    public float speed = 3f;

    private float _anim = 0f;
    private int _prevDots = -1;
    private static string[] _dotStrings = InitialDots(3);

    static string[] InitialDots(int dots)
    {
        var strings = new string[dots];
        for (int i = 0; i < dots; i++)
        {
            strings[i] = new string('.', i + 1);
        }
        return strings;
    }

    static void UpdateDotsArrayIfNeeded(int dots)
    {
        int oldDots = _dotStrings.Length;
        if (dots <= oldDots) return;
        
        Array.Resize(ref _dotStrings, dots);
        for (int i = oldDots; i < dots; i++)
        {
            _dotStrings[i] = new string('.', i + 1);
        }
    }

    void OnValidate()
    {
        text ??= GetComponent<Text>();
    }
    
    void OnEnable()
    {
        _anim = 0f;
        _prevDots = -1;
    }

    void Update()
    {
        UpdateDotsArrayIfNeeded(maxDots);
        _anim = Mathf.Repeat(_anim + Time.deltaTime * speed, maxDots);
        int curDots = Mathf.FloorToInt(_anim);
        if (_prevDots != curDots)
        {
            text.text = _dotStrings[curDots];
            _prevDots = curDots;
        }
    }
}