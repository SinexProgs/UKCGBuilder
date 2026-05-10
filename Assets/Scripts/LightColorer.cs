using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightColorer : MonoBehaviour
{
    public Light _light;

    float startIntensity;
    Color startColor;
    bool wave;

    void Awake()
    {
        startIntensity = _light.intensity;
        startColor = _light.color;
    }

    void LateUpdate()
    {
        if (wave)
        {
            float intensity = Mathf.Lerp(0.25f, 1f, Mathf.Sin(Time.timeSinceLevelLoad * (3f * 3.5f)) / 2f + 0.5f) * startIntensity;
            _light.intensity = intensity;
        }
    }

    static int isHoveredProperty = Shader.PropertyToID("_Hovered");
    static int isSelectedProperty = Shader.PropertyToID("_Selected");
    static int isNegSelectedProperty = Shader.PropertyToID("_NegSelected");
    static int isGhostingProperty = Shader.PropertyToID("_Ghosting");

    public void SetPropertyBlock(MaterialPropertyBlock prop)
    {
        SettingsContainer settings = SettingsManager.settings;
        float hovered = prop.GetFloat(isHoveredProperty);
        float selected = prop.GetFloat(isSelectedProperty);
        float negSelected = prop.GetFloat(isNegSelectedProperty);
        float ghosting = prop.GetFloat(isGhostingProperty);
        wave = (hovered + selected + negSelected + ghosting) > 0;
        if (wave)
        {
            Color color = Color.black;
            if (ghosting > 0f)
            {
                color += settings.ghostingColor3D;
            }
            else
            {
                if (hovered > 0f)
                    color += settings.hoveredColor3D;
                if (selected + negSelected > 0f)
                    color += Color.Lerp(settings.selectColor3D, settings.negSelectColor3D, negSelected);
            }
            _light.color = color;
        }
        else
        {
            _light.intensity = startIntensity;
            _light.color = startColor;
        }
    }
}
