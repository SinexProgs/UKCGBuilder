using System;
using SinexProgs.Helpers;
using UnityEngine;

using IU = InputUtils;

[Serializable]
public struct Keys : IEquatable<Keys>
{
    public KeyCode key1;
    public KeyCode key2;
    public KeyCode key3;
    
    public Keys(KeyCode key1 = KeyCode.None, KeyCode key2 = KeyCode.None, KeyCode key3 = KeyCode.None)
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
        if (!IsAnyKeySet())
        {
            return "<color=#FFBFBF>[NO BIND]</color>";
        }
        
        bool key1Bound = key1 != KeyCode.None;
        bool key2Bound = key2 != KeyCode.None;
        bool key3Bound = key3 != KeyCode.None;

        bool firstAdded = false;

        string result = string.Empty;

        if (key1Bound)
        {
            result     += key1.ToKeyName();
            firstAdded =  true;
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

    public bool IsAnyKeySet() => key1 != KeyCode.None || key2 != KeyCode.None || key3 != KeyCode.None;
    public bool AreAllKeysSet() => key1 != KeyCode.None && key2 != KeyCode.None && key3 != KeyCode.None;
    
    public bool InputIsHeld()
    {
        return !Hotkeys.MuteAllControls && IsAnyKeySet() && 
               IU.GetKeyOrIfNotSet(key1) && IU.GetKeyOrIfNotSet(key2) && IU.GetKeyOrIfNotSet(key3);
    }
    public bool InputIsDown()
    {
        return !Hotkeys.MuteAllControls && IsAnyKeySet() && (
            (IU.GetKeyDownIfSet(key1) && IU.GetKeyOrIfNotSet(key2) && IU.GetKeyOrIfNotSet(key3)) ||
            (IU.GetKeyOrIfNotSet(key1) && IU.GetKeyDownIfSet(key2) && IU.GetKeyOrIfNotSet(key3)) ||
            (IU.GetKeyOrIfNotSet(key1) && IU.GetKeyOrIfNotSet(key2) && IU.GetKeyDownIfSet(key3)));
    }
    public float InputGetValue()
    {
        if (Hotkeys.MuteAllControls || !IsAnyKeySet()) return 0f;
        return UsefulFunctions.Min(
            IU.GetKeyValueOrIfNotSet(key1), IU.GetKeyValueOrIfNotSet(key2), IU.GetKeyValueOrIfNotSet(key3));
    }
    public float InputGetValueDown()
    {
        if (Hotkeys.MuteAllControls || !IsAnyKeySet()) return 0f;
        return UsefulFunctions.Min(
            IU.GetKeyValueDownOrIfNotSet(key1), IU.GetKeyValueDownOrIfNotSet(key2), IU.GetKeyValueDownOrIfNotSet(key3));
    }

    public (int key1, int key2, int key3) Serialize()
    {
        return ((int)key1, (int)key2, (int)key3);
    }
    public void Deserialize(int char1, int char2, int char3)
    {
        key1 = (KeyCode)char1;
        key2 = (KeyCode)char2;
        key3 = (KeyCode)char3;
    }
    
    public static bool operator ==(Keys left, Keys right)
    {
        return left.key1 == right.key1 && left.key2 == right.key2 && left.key3 == right.key3;
    }

    public static bool operator !=(Keys left, Keys right)
    {
        return !(left == right);
    }

    public bool Equals(Keys other)
    {
        return key1 == other.key1 && key2 == other.key2 && key3 == other.key3;
    }

    public override bool Equals(object obj)
    {
        return obj is Keys other && Equals(other);
    }

    public override int GetHashCode()
    {
        unchecked
        {
            var hashCode = (int)key1;
            hashCode = (hashCode * 397) ^ (int)key2;
            hashCode = (hashCode * 397) ^ (int)key3;
            return hashCode;
        }
    }
}