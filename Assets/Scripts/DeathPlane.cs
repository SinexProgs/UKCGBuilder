using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    public GameObject deathPlane;
    public bool isEnemy;
    
    void Start()
    {
        SettingsManager.onSettingsLoaded.AddListener(UpdateState);
    }

    bool prevShowDeathGrid = true;
    void Update()
    {
        var settings = SettingsManager.settings;
        bool show = isEnemy ? settings.showEnemyDeathGrid : settings.showDeathGrid;
        if (show != prevShowDeathGrid)
        {
            prevShowDeathGrid = show;
            UpdateState();
        }
    }

    void UpdateState(SettingsContainer settings)
    {
        deathPlane.SetActive(isEnemy ? settings.showEnemyDeathGrid : settings.showDeathGrid);
    }

    void UpdateState() => UpdateState(SettingsManager.settings);
}
