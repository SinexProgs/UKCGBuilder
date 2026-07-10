using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.UI;

public class SettingsWindow : MonoBehaviour
{
    public TabSwitch tabSwitch;
    [Header("General Tab")]
    public Toggle uncappedHeightToggle;
    public Toggle undoRecordSelectionChangesToggle;
    public FlagsDropdown UIScalingFlagsDropdown;
    public Text UIScalingFlagsLabel;
    public SliderRound UIScaleSlider;
    public Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    [Header("Visual Tab")]
    public Dropdown qualityDropdown;
    public Toggle bigCrosshairToggle;
    public Toggle showEnemyDeathGridToggle;
    public Toggle showDeathGridToggle;
    public Toggle showPrefabMeshToggle;
    public Toggle columnHeightColorToggle;
    public Dropdown jumpPadRenderDropdown;
    public ColorPickerTrigger hoveredColor;
    public ColorPickerTrigger selectColor;
    public ColorPickerTrigger negSelectColor;
    public ColorPickerTrigger ghostingColor;
    [Header("Camera Tab")]
    public SliderRound sensetivitySlider;
    public SliderRound regularSpeedSlider;
    public SliderRound sprintSpeedSlider;
    public Slider perspFOVSlider;
    public SliderRound orthoSizeSlider;
    
    public void ResetAll()
    {
        if (tabSwitch.CurrentTab != 3)
        {
            DialogWindow.instance.Show("Are you sure?",
                                    "<color=#ffcccb>All</color> settings will be reset to default!",
                                    new("<color=#ffcccb>Reset all</color>", SettingsManager.ResetAllSettings),
                                    new("Cancel", null));
        }
        else
        {
            DialogWindow.instance.Show("Are you sure?",
                                    "<color=#ffcccb>All</color> controls will be reset to default!",
                                    new("<color=#ffcccb>Reset all</color>", SettingsManager.ResetAllControls),
                                    new("Cancel", null));
        }
    }
    public void Cancel()
    {
        SettingsManager.RevertSettings();
        gameObject.SetActive(false);
    }
    public void Apply()
    {
        ApplyScale();
        SettingsManager.SaveSettings();
        UIBindingLine.onBindsApply?.Invoke();
        SettingsManager.SaveControls();
        gameObject.SetActive(false);
    }


    public void Open()
    {
        gameObject.SetActive(true);
    }
    
    private float tempScale = 1f;
    
    public void ApplyScale()
    {
        GetContainer().uiScalingFactor = tempScale;
    }

    private static Resolution[] resolutions;
    
    void Awake()
    {
        resolutions = Screen.resolutions.Reverse().ToArray();
        
        SettingsManager.onSettingsLoaded.AddListener(UpdateAllSettings);

        uncappedHeightToggle.onValueChanged.AddListener(x => GetContainer().uncappedHeight = x);
        undoRecordSelectionChangesToggle.onValueChanged.AddListener(x => GetContainer().undoRecordSelectionChanges = x);
        UIScalingFlagsDropdown.onValueChanged.AddListener(x =>
        {
            GetContainer().uiScalingMode = (UIScalingMode)x;
            UpdateUIScalingText();
        });
        //UIScaleSlider.onValueChanged.AddListener(x => GetContainer().uiScalingFactor = x);
        UIScaleSlider.onValueChanged.AddListener(x => tempScale = x);
        SetupResolutionDD();
        resolutionDropdown.onValueChanged.AddListener(x => GetContainer().resolution = resolutions[x].ToVector2Int());
        fullscreenToggle.onValueChanged.AddListener(x => GetContainer().fullscreen = x);
        
        UpdateUIScalingText();

        qualityDropdown.onValueChanged.AddListener(x => GetContainer().quality = x);
        bigCrosshairToggle.onValueChanged.AddListener(x => GetContainer().bigCrosshair = x);
        showEnemyDeathGridToggle.onValueChanged.AddListener(x => GetContainer().showEnemyDeathGrid = x);
        showDeathGridToggle.onValueChanged.AddListener(x => GetContainer().showDeathGrid = x);
        showPrefabMeshToggle.onValueChanged.AddListener(x => GetContainer().showPrefabMesh = !x); // Inversed toggle to use simpler name
        columnHeightColorToggle.onValueChanged.AddListener(x => GetContainer().columnHeightColor = x);
        jumpPadRenderDropdown.onValueChanged.AddListener(x => GetContainer().jumpPadRender = (JumpPadRender)x);
        hoveredColor.onValueChanged.AddListener(x => GetContainer().hoveredColor3D = x);
        selectColor.onValueChanged.AddListener(x => GetContainer().selectColor3D = x);
        negSelectColor.onValueChanged.AddListener(x => GetContainer().negSelectColor3D = x);
        ghostingColor.onValueChanged.AddListener(x => GetContainer().ghostingColor3D = x);

        sensetivitySlider.onValueChanged.AddListener(x => GetContainer().cameraSensetivity = x);
        regularSpeedSlider.onValueChanged.AddListener(x => GetContainer().cameraSpeed = x);
        sprintSpeedSlider.onValueChanged.AddListener(x => GetContainer().cameraSprintSpeed = x);
        perspFOVSlider.onValueChanged.AddListener(x => GetContainer().fov = x);
        orthoSizeSlider.onValueChanged.AddListener(x => GetContainer().orthoSize = x);

        gameObject.SetActive(false);

        void SetupResolutionDD()
        {
            resolutionDropdown.ClearOptions();
            foreach (var res in resolutions)
            {
                resolutionDropdown.options.Add(new Dropdown.OptionData(string.Concat(res.width.ToString(), "x", res.height.ToString())));
            }
        }
    }

    static SettingsContainer GetContainer()
    {
        return SettingsManager.settings;
    }

    void OnDestroy()
    {
        SettingsManager.onSettingsLoaded.RemoveListener(UpdateAllSettings);
    }

    void OnEnable()
    {
        UpdateAllSettings(SettingsManager.settings);
        ViewportUI.instance.SetFocused(false, gameObject);
        Hotkeys.MuteAllControls = true;
    }
    void OnDisable()
    {
        ViewportUI.instance.SetFocused(true, gameObject);
        Hotkeys.MuteAllControls = false;
    }

    private bool prevFullscreen = true;
    void Update()
    {
        if (SettingsManager.settings.fullscreen != prevFullscreen)
        {
            prevFullscreen = SettingsManager.settings.fullscreen;
            resolutionDropdown.interactable = SettingsManager.settings.fullscreen;
        }
    }

    void UpdateAllSettings(SettingsContainer settings)
    {
        uncappedHeightToggle.isOn = settings.uncappedHeight;
        undoRecordSelectionChangesToggle.isOn = settings.undoRecordSelectionChanges;
        UIScalingFlagsDropdown.value = (int)settings.uiScalingMode;
        UpdateUIScalingText();
        UIScaleSlider.value = settings.uiScalingFactor;
        resolutionDropdown.value = FindClosestResIndex();
        fullscreenToggle.isOn = settings.fullscreen;

        qualityDropdown.value = settings.quality;
        bigCrosshairToggle.isOn = settings.bigCrosshair;
        showEnemyDeathGridToggle.isOn = settings.showEnemyDeathGrid;
        showDeathGridToggle.isOn = settings.showDeathGrid;
        showPrefabMeshToggle.isOn = !settings.showPrefabMesh; // Inversed toggle to use simpler name
        columnHeightColorToggle.isOn = settings.columnHeightColor;
        jumpPadRenderDropdown.value = (int)settings.jumpPadRender;
        hoveredColor.value = settings.hoveredColor3D;
        selectColor.value = settings.selectColor3D;
        negSelectColor.value = settings.negSelectColor3D;
        ghostingColor.value = settings.ghostingColor3D;

        sensetivitySlider.value = settings.cameraSensetivity;
        regularSpeedSlider.value = settings.cameraSpeed;
        sprintSpeedSlider.value = settings.cameraSprintSpeed;
        perspFOVSlider.value = settings.fov;
        orthoSizeSlider.value = settings.orthoSize;

        QualitySettings.SetQualityLevel(settings.quality, true);

        int FindClosestResIndex()
        {
            var screenResSum = settings.resolution.x + settings.resolution.y;
            int prevDiff = int.MaxValue;
            int outIndex = 0;
            for (int i = 0; i < resolutions.Length; i++)
            {
                var curRes = resolutions[i];
                var curResSum = curRes.width + curRes.height;
                var curDiff = Math.Abs(curResSum - screenResSum);
                if (curDiff == 0) return i;
                if (curDiff < prevDiff)
                {
                    prevDiff = curDiff;
                    outIndex = i;
                }
            }

            return outIndex;
        }
    }

    void UpdateUIScalingText()
    {
        const string noneName = "Never scale";
        const string biggerName = "Scale if highres";
        const string smallerName = "Scale if lowres";
        const string bothName = "Always scale";
        
        switch ((UIScalingMode)UIScalingFlagsDropdown.value)
        {
            case UIScalingMode.None:
                UIScalingFlagsLabel.text = noneName;
                break;
            case UIScalingMode.IfBigger:
                UIScalingFlagsLabel.text = biggerName;
                break;
            case UIScalingMode.IfSmaller:
                UIScalingFlagsLabel.text = smallerName;
                break;
            case UIScalingMode.IfBigger | UIScalingMode.IfSmaller:
                UIScalingFlagsLabel.text = bothName;
                break;
        }
    }
}
