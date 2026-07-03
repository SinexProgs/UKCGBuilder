using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class PrefabModelMatcher : MonoBehaviour
{
    public GameObject[] meshes;
    public GameObject[] bounds;
    public GameObject jumpPadLight;
    public GameObject jumpPadParticles1;
    public GameObject jumpPadParticles2;
    public GameObject jumpPadGlow;

    void Start()
    {
        SettingsManager.onSettingsLoaded.AddListener(UpdateModel);
        Toolbar.onPrefabFilterChanged += UpdateModel;
        UpdateModel(SettingsManager.settings);
    }

    public void UpdateModel(SettingsContainer settings, PrefabFilterFlag mask)
    {
        bool showMesh = settings.showPrefabMesh;
        bool showBounds = !settings.showPrefabMesh;
        int length = meshes.Length;
        for (int i = 0; i < length; i++)
        {
            meshes[i].SetActive(showMesh);
            bounds[i].SetActive(showBounds);
        }
        var render = settings.jumpPadRender;
        jumpPadLight.SetActive((render == JumpPadRender.LightOnly || render == JumpPadRender.LightNParticles) && (mask & PrefabFilterFlag.JumpPad) == PrefabFilterFlag.JumpPad);
        bool particles = render == JumpPadRender.ParticlesOnly || render == JumpPadRender.LightNParticles;
        jumpPadParticles1.SetActive(particles);
        jumpPadParticles2.SetActive(particles);
        jumpPadGlow.SetActive(particles);
    }

    public void UpdateModel(SettingsContainer settings)
    {
        UpdateModel(settings, SettingsManager.values.prefabFilterFlag);
    }
    
    public void UpdateModel(PrefabFilterFlag mask)
    {
        UpdateModel(SettingsManager.settings, mask);
    }
}

public enum JumpPadRender
{
    Simple, LightOnly, ParticlesOnly, LightNParticles
}