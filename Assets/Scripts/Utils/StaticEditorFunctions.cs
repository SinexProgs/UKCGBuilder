using System;
using System.Collections.Generic;

public static class StaticEditorFunctions
{
    public static CellPrefab GetPrefabFromNum(int num) => num switch
    {
        0 => CellPrefab.None,
        1 => CellPrefab.Melee,
        2 => CellPrefab.Projectile,
        3 => CellPrefab.JumpPad,
        4 => CellPrefab.Stairs,
        5 => CellPrefab.Hideous,
        _ => CellPrefab.None
    };
    public static int GetPrefabOrderNumber(this CellPrefab prefab) => prefab switch
    {
        CellPrefab.None => 0,
        CellPrefab.Melee => 1,
        CellPrefab.Projectile => 2,
        CellPrefab.JumpPad => 3,
        CellPrefab.Stairs => 4,
        CellPrefab.Hideous => 5,
        _ => 0
    };
    
    public static string GetPrefabPrint(this CellPrefab prefab)
    {
        switch (prefab)
        {
            case CellPrefab.None:       return "0 (None)";
            case CellPrefab.Melee:      return "n (Melee)";
            case CellPrefab.Projectile: return "p (Projectile)";
            case CellPrefab.JumpPad:    return "J (Jump Pad)";
            case CellPrefab.Stairs:     return "s (Stairs)";
            case CellPrefab.Hideous:    return "H (Hideous Mass)";
            default: return "<color=red>THIS IS A BUG, REPORT THIS!</color>";
        }
    }
}
