using UnityEngine;
using UnityEngine.UI;

public class ImmersivePrefabChangePopup : MonoBehaviour
{
    public Dropdown prefabDropdown;
    
    void Update()
    {
        if (Hotkeys.CopyPrefabToCurrent.IsDown() && ColumnData.HoveredColumn)
        {
            prefabDropdown.value = ColumnData.HoveredColumn.cellData.prefab.GetPrefabOrderNumber();
            SettingsManager.values.selectedPrefab = ColumnData.HoveredColumn.cellData.prefab;
        }
    }
}