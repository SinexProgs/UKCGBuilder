using System;
using UnityEngine;

using static InputUtils;

[Serializable]
public class Binding
{
    [NonSerialized] public string name;
    public Keys keys;

    [NonSerialized] public readonly Keys origKeys;
    
    public Binding(string name, KeyCode key)
    {
        this.name = name;
        keys      = new Keys(key);
        origKeys  = keys;
    }
    public Binding(string name, KeyCode key1, KeyCode key2)
    {
        this.name = name;
        keys      = new Keys(key1, key2);
        origKeys  = keys;
    }
    public Binding(string name, KeyCode key1, KeyCode key2, KeyCode key3)
    {
        this.name = name;
        keys      = new Keys(key1, key2, key3);
        origKeys  = keys;
    }

    public void Reset()
    {
        keys = origKeys;
    }
    public void Clear()
    {
        keys = new Keys();
    }

    public bool IsModified()
    {
        return keys != origKeys;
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