using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CellData
{
    public int x, y;
    public int height;
    public CellPrefab prefab = CellPrefab.None;

    public CellData(int x, int y)
    {
        this.x = x;
        this.y = y;
        height = 0;
        prefab = CellPrefab.None;
    }

    public void SetHeightFromSave(string num)
    {
        num = num.Replace("(", "").Replace(")", "");
        if (!int.TryParse(num, out height))
            Debug.LogError($"Unable to parse height at {x.ToString()} {y.ToString()}");
    }

    public void SetPrefabFromSave(char prefab)
    {
        this.prefab = (CellPrefab)prefab;
        //Debug.LogErrorFormat("Unable to parse prefab ({2}) at {0} {1}", x, y, prefab);
    }

    public void SetHeight(int height)
    {
        if (SettingsManager.settings.uncappedHeight) { this.height = height; return; }
        if (height > 50) { this.height = 50; return; }
        if (height < -50) { this.height = -50; return; }
        this.height = height;
    }
    
    /*public void SetPrefab(CellPrefab prefab)
    {
        //TODODONE: Figure out what was actually causing problem with out of range enum and get rid of this stupid shit.
        //Also revert all SetPrefab and GetPrefab to just .prefab
        if (prefab < CellPrefab.None) { this.prefab = CellPrefab.None; return; }
        this.prefab = prefab;
    }*/

    public int GetHeight()
    {
        if (SettingsManager.settings.uncappedHeight) return height;
        if (height > 50) return 50;
        if (height < -50) return -50;
        return height;
    }

    public string GetHeightForSave()
    {
        string str = GetHeight().ToString();
        if (str.Length > 1) str = '('+str+')';
        return str;
    }

    /*public CellPrefab GetPrefab()
    {
        return prefab;
    }*/

    public char GetPrefabForSave()
    {
        return (char)prefab;
    }

    public void SwapWith(CellData other)
    {
        //int xBuf = x, yBuf = y, heightBuf = height;
        int heightBuf = height;
        CellPrefab prefabBuf = prefab;
        
        //x = other.x; y = other.y;
        height = other.height;
        prefab = other.prefab;

        //other.x = xBuf; other.y = yBuf;
        other.height = heightBuf;
        other.prefab = prefabBuf;
    }
}

public enum CellPrefab
{
    None = '0',
    Melee = 'n',
    Projectile = 'p',
    JumpPad = 'J',
    Stairs = 's',
    Hideous = 'H'
}