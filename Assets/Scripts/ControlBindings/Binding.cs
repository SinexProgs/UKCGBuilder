using UnityEngine;

using static InputUtils;

public class Binding
{
    public Keys keys;

    public readonly Keys origKeys;
    
    public Binding(KeyCode key)
    {
        keys = new Keys(key);
        origKeys = keys;
    }
    public Binding(KeyCode key1, KeyCode key2)
    {
        keys = new Keys(key1, key2);
        origKeys = keys;
    }
    public Binding(KeyCode key1, KeyCode key2, KeyCode key3)
    {
        keys = new Keys(key1, key2, key3);
        origKeys = keys;
    }

    public void Reset()
    {
        keys = origKeys;
    }
    public void Clear()
    {
        keys = new Keys();
    }
    
    public bool IsHeld()
    {
        KeyCode key1 = keys.key1, key2 = keys.key2, key3 = keys.key3;
        return !Hotkeys.MuteAllControls && GetKeyOrIfNotSet(key1) && GetKeyOrIfNotSet(key2) && GetKeyOrIfNotSet(key3);
    }
    public bool IsDown()
    {
        KeyCode key1 = keys.key1, key2 = keys.key2, key3 = keys.key3;
        return !Hotkeys.MuteAllControls && (
               (GetKeyDownIfSet(key1) && GetKeyOrIfNotSet(key2) && GetKeyOrIfNotSet(key3)) ||
               (GetKeyOrIfNotSet(key1) && GetKeyDownIfSet(key2) && GetKeyOrIfNotSet(key3)) ||
               (GetKeyOrIfNotSet(key1) && GetKeyOrIfNotSet(key2) && GetKeyDownIfSet(key3)));
    }
    
    public (char key1, char key2, char key3) Serialize()
    {
        return keys.Serialize();
    }
    public void Deserialize(char char1, char char2, char char3)
    {
        keys.Deserialize(char1, char2, char3);
    }
}

public struct Keys
{
    public KeyCode key1;
    public KeyCode key2;
    public KeyCode key3;
    
    public Keys(KeyCode key)
    {
        key1 = key;
        key2 = KeyCode.None;
        key3 = KeyCode.None;
    }
    public Keys(KeyCode key1, KeyCode key2)
    {
        this.key1 = key1;
        this.key2 = key2;
        key3 = KeyCode.None;
    }
    public Keys(KeyCode key1, KeyCode key2, KeyCode key3)
    {
        this.key1 = key1;
        this.key2 = key2;
        this.key3 = key3;
    }

    public void Clear()
    {
        key1 = KeyCode.None;
        key2 = KeyCode.None;
        key3 = KeyCode.None;
    }

    public void CloseGaps()
    {
        if (key1 == KeyCode.None)
        {
            if (key2 != KeyCode.None)
            {
                key1 = key2;
                key2 = KeyCode.None;
            }
            else if (key3 != KeyCode.None)
            {
                key1 = key3;
                key3 = KeyCode.None;
            }
        }
        if (key2 == KeyCode.None && key3 != KeyCode.None)
        {
            key2 = key3;
            key3 = KeyCode.None;
        }
    }
    
    public string GetCombinationString()
    {
        bool key1Bound = key1 != KeyCode.None;
        bool key2Bound = key2 != KeyCode.None;
        bool key3Bound = key3 != KeyCode.None;

        bool firstAdded = false;

        string result = string.Empty;

        if (key1Bound)
        {
            result += key1.ToKeyName();
            firstAdded = true;
        }
        if (key2Bound)
        {
            if (firstAdded)
                result += $"+{key2.ToKeyName()}";
            else
                result += key2.ToKeyName();
            firstAdded = true;
        }
        if (key3Bound)
        {
            if (firstAdded)
                result += $"+{key3.ToKeyName()}";
            else
                result += key3.ToKeyName();
        }

        return result;
    }
    public int GetAmountOfBoundKeys()
    {
        int result = 0;
        if (key1 != KeyCode.None) result++;
        if (key2 != KeyCode.None) result++;
        if (key3 != KeyCode.None) result++;
        return result;
    }
    
    public (char key1, char key2, char key3) Serialize()
    {
        return ((char)key1, (char)key2, (char)key3);
    }
    public void Deserialize(char char1, char char2, char char3)
    {
        key1 = (KeyCode)char1;
        key2 = (KeyCode)char2;
        key3 = (KeyCode)char3;
    }
}