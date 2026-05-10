using System;
using UnityEngine;

using static InputUtils;

[Serializable]
public class Binding
{
    [NonSerialized] public string name;
    public Keys keys;
    public Keys altKeys;

    [field:NonSerialized] public Keys origKeys { get; private set; }
    [field:NonSerialized] public Keys origAltKeys { get; private set; }

    private float _repeatTimer = 0f;
    private int _lastTimerUpdateFrame = -1;
    
    private const float _defaultRepeatDelay = 0.5f;
    private const float _defaultRepeatInterval = 0.075f;
    
    /*public Binding(string name, KeyCode key1 = KeyCode.None, KeyCode key2 = KeyCode.None, KeyCode key3 = KeyCode.None)
    {
        this.name = name;
        keys      = new Keys(key1, key2, key3);
        altKeys   = new Keys();
        origKeys  = keys;
    }*/
    public Binding(string name, 
        KeyCode key1 = KeyCode.None, KeyCode key2 = KeyCode.None, KeyCode key3 = KeyCode.None, 
        KeyCode altkey1 = KeyCode.None, KeyCode altkey2 = KeyCode.None, KeyCode altkey3 = KeyCode.None)
    {
        this.name   = name;
        keys        = new Keys(key1, key2, key3);
        altKeys     = new Keys(altkey1, altkey2, altkey3);
        origKeys    = keys;
        origAltKeys = altKeys;
    }

    public void Reset()
    {
        keys = origKeys;
        altKeys = origAltKeys;
    }
    public void Clear()
    {
        keys = new Keys();
        altKeys = new Keys();
    }
    
    public void SetOriginalKeys(Keys k) => origKeys = k;
    public void SetOriginalAltKeys(Keys k) => origAltKeys = k;

    public bool IsModified()
    {
        return keys != origKeys;
    }

    public bool IsAltModified()
    {
        return altKeys != origAltKeys;
    }
    
    public bool IsHeld() => keys.InputIsHeld() || altKeys.InputIsHeld();
    public bool IsDown() => keys.InputIsDown() || altKeys.InputIsDown();
    public float GetValue() => Mathf.Max(keys.InputGetValue(), altKeys.InputGetValue());
    public float GetValueDown() => Mathf.Max(keys.InputGetValueDown(), altKeys.InputGetValueDown());

    public bool IsDownRepeated(float repeatDelay = _defaultRepeatDelay, float repeatInterval = _defaultRepeatInterval)
    {
        if (IsDown())
        {
            _repeatTimer = repeatDelay;
            return true;
        }

        if (IsHeld())
        {
            if (_lastTimerUpdateFrame != Time.frameCount)
            {
                _repeatTimer -= Time.deltaTime;
                _lastTimerUpdateFrame = Time.frameCount;
            }
            if (_repeatTimer > 0f) return false;
            
            _repeatTimer += repeatInterval;
            return true;
        }

        _repeatTimer = 0f;
        return false;
    }
    public float GetValueDownRepeated(float repeatDelay = _defaultRepeatDelay, float repeatInterval = _defaultRepeatInterval) => 
        IsDownRepeated() ? GetValue() : 0f;

    public string GetCombinationString(HotkeyTextParams textParams) => GetCombinationString(textParams.slash, textParams.color);
    public string GetCombinationString(bool useSlash = false, string orColor = "")
    {
        if (altKeys.IsAnyKeySet())
            return keys.GetCombinationString() + 
                   (!string.IsNullOrEmpty(orColor), useSlash) switch
                   {
                       (false, false) => " or ",
                       (true,  false) => $" <color={orColor}>or</color> ",
                       (false,  true) => "/",
                       (true,   true) => $"<color={orColor}>/</color>"
                   } + altKeys.GetCombinationString();
        return keys.GetCombinationString();
    }

    public (int key1, int key2, int key3) Serialize()
    {
        return keys.Serialize();
    }
    public (int key1, int key2, int key3) SerializeAlt()
    {
        return keys.Serialize();
    }
    public void Deserialize(int char1, int char2, int char3)
    {
        keys.Deserialize(char1, char2, char3);
    }
    public void DeserializeAlt(int char1, int char2, int char3)
    {
        keys.Deserialize(char1, char2, char3);
    }
}