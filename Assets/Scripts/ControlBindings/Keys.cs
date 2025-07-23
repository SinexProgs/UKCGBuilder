using System;
using UnityEngine;

[Serializable]
public struct Keys : IEquatable<Keys>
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
        key3      = KeyCode.None;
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