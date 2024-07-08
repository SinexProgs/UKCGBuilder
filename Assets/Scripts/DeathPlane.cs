using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeathPlane : MonoBehaviour
{
    public GameObject deathPlane;
    
    void Start()
    {
        SettingsManager.onSettingsLoaded.AddListener(UpdateState);
    }

    bool prevShowDeathGrid = true;
    void Update()
    {
        var settings = SettingsManager.settings;
        if (settings.showDeathGrid != prevShowDeathGrid)
        {
            prevShowDeathGrid = settings.showDeathGrid;
            UpdateState();
        }
    }

    void UpdateState(SettingsContainer settings)
    {
        deathPlane.SetActive(settings.showDeathGrid);
    }

    void UpdateState() => UpdateState(SettingsManager.settings);
}
