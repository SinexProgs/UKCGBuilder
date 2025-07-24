using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

public class SettingsManager : MonoBehaviour
{
    public static SettingsContainer settings = new SettingsContainer();
    public static SettingsContainer prevSettings = new SettingsContainer();
    public static EditorValuesContainer values = new EditorValuesContainer();

    public static SettingsManager instance;

    public static UnityEvent<SettingsContainer> onSettingsLoaded = new UnityEvent<SettingsContainer>();
    public static UnityEvent<EditorValuesContainer> onValuesLoaded = new UnityEvent<EditorValuesContainer>();
    public static UnityEvent onControlsLoaded = new UnityEvent();

    void Awake()
    {
        instance = this;
        columnHeightColorKW = GlobalKeyword.Create("COLUMN_HEIGHTCOLOR");
        onSettingsLoaded.AddListener(UpdateShaderProperties);
        LoadSettings();
        LoadValues();
        LoadControls();
        
#if UNITY_WEBGL && !UNITY_EDITOR
        WebGLUtils.DebugLog(Application.persistentDataPath);
#endif
    }

    //TODO: This doesn't seem to help? The values just refuse to save on WebGL most of the time.
#if UNITY_WEBGL && !UNITY_EDITOR
    private const float valuesAutoSaveSlowSpeed = 1f / 10f;
    private const float valuesAutoSaveFastSpeed = 1f / 4f;
    private float valuesAutoSaveTimer = 0f;
    
    void LateUpdate()
    {
        bool activeEditing = ViewportUI.instance.HitAnyColumn || ColumnData.AmountOfSubscribedForChanges > 0;
        valuesAutoSaveTimer += Time.deltaTime * (activeEditing ? valuesAutoSaveSlowSpeed : valuesAutoSaveFastSpeed);
        if (valuesAutoSaveTimer >= 1f)
        {
            valuesAutoSaveTimer = 0f;
            SaveValues();
        }
    }
#endif
    
    void OnApplicationQuit()
    {
        SaveValues();
    }

    static int hoveredColorPropID = Shader.PropertyToID("_HoverColor");
    static int selectColorPropID = Shader.PropertyToID("_SelectColor");
    static int negSelectColorPropID = Shader.PropertyToID("_NegSelectColor");
    static int ghostingColorPropID = Shader.PropertyToID("_GhostingColor");
    static int errorColorPropID = Shader.PropertyToID("_ErrorColor");

    static GlobalKeyword columnHeightColorKW;
    public void UpdateShaderProperties(SettingsContainer settings)
    {
        // Colors
        Shader.SetGlobalColor(hoveredColorPropID, settings.hoveredColor3D);
        Shader.SetGlobalColor(selectColorPropID, settings.selectColor3D);
        Shader.SetGlobalColor(negSelectColorPropID, settings.negSelectColor3D);
        Shader.SetGlobalColor(ghostingColorPropID, settings.ghostingColor3D);
        Shader.SetGlobalColor(errorColorPropID, settings.errorColor3D);
        
        // Keywords
        Shader.SetKeyword(columnHeightColorKW, settings.columnHeightColor);
    }

    const string fileName = "settings.json";
    const string backupFileName = "backupSettings.json";
    const string valuesFileName = "editorValues.json";
    const string controlsFileName = "controls.bin";
    const string backupControlsFileName = "backupControls.bin";
#if UNITY_WEBGL && !UNITY_EDITOR
    static string settingsFolderPath = Application.persistentDataPath;
#else
    static string settingsFolderPath = Application.streamingAssetsPath;
#endif
    static string GetPath() => Path.Combine(settingsFolderPath, fileName);
    static string GetBackupPath() => Path.Combine(settingsFolderPath, backupFileName);
    static string GetValuesPath() => Path.Combine(settingsFolderPath, valuesFileName);
    static string GetControlsPath() => Path.Combine(settingsFolderPath, controlsFileName);
    static string GetBackupControlsPath() => Path.Combine(settingsFolderPath, backupControlsFileName);

    public static void LoadSettings()
    {
        string path = GetPath();
        if (!File.Exists(path))
        {
            Debug.Log("New settings created.");
            SaveSettings();
        }
        else
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path), settings);
            settings.CopyToOther(prevSettings);
        }
        onSettingsLoaded.Invoke(settings);
    }
    public static void SaveSettings()
    {
        string path = GetPath();
        if (!Directory.Exists(settingsFolderPath))
            Directory.CreateDirectory(settingsFolderPath);
        File.WriteAllText(path, JsonUtility.ToJson(settings, true));
        settings.CopyToOther(prevSettings);
        onSettingsLoaded.Invoke(settings);
    }

    public static void LoadValues()
    {
        string path = GetValuesPath();
        if (!File.Exists(path))
        {
            Debug.Log("New values created.");
            SaveValues();
        }
        else
        {
            JsonUtility.FromJsonOverwrite(File.ReadAllText(path), values);
        }
        onValuesLoaded.Invoke(values);
    }
    public static void SaveValues()
    {
        string path = GetValuesPath();
        if (!Directory.Exists(settingsFolderPath))
            Directory.CreateDirectory(settingsFolderPath);
        File.WriteAllText(path, JsonUtility.ToJson(values, true));
        onValuesLoaded.Invoke(values);
    }

    public static void LoadControls()
    {
        string path = GetControlsPath();
        if (!File.Exists(path))
        {
            Debug.Log("New controls created.");
            SaveControls();
        }
        else
        {
            Hotkeys.Deserialize(File.ReadAllText(path));
        }
        onControlsLoaded.Invoke();
    }
    public static void SaveControls()
    {
        string path = GetControlsPath();
        if (!Directory.Exists(settingsFolderPath))
            Directory.CreateDirectory(settingsFolderPath);
        File.WriteAllText(path, Hotkeys.Serialize());
        onControlsLoaded.Invoke();
    }

    public static void ResetAllSettings()
    {
        settings = new SettingsContainer();
        string path = GetPath();
        string backupPath = GetBackupPath();
        if (File.Exists(path))
        {
            if (File.Exists(backupPath))
                File.Delete(backupPath);

            File.Copy(path, backupPath);
        }
        SaveSettings();
        onSettingsLoaded.Invoke(settings);
    }
    public static void ResetAllControls()
    {
        Hotkeys.ResetAll();
        string path = GetControlsPath();
        string backupPath = GetBackupControlsPath();
        if (File.Exists(path))
        {
            if (File.Exists(backupPath))
                File.Delete(backupPath);

            File.Copy(path, backupPath);
        }
        SaveControls();
        UIBindingLine.onBindsSync?.Invoke();
    }
    public static void RevertSettings()
    {
        prevSettings.CopyToOther(settings);
        onSettingsLoaded.Invoke(settings);
        UIBindingLine.onBindsRevert?.Invoke();
    }

    public static void SetProperty(string property, object value, bool runSave = false)
    {
        settings.GetType().GetField(property).SetValue(settings, value);
        if (runSave) SaveSettings();
    }
    public static T GetProperty<T>(string property)
    {
        return (T)settings.GetType().GetField(property).GetValue(settings);
    }
    public static object GetPropertyObject(string property)
    {
        return settings.GetType().GetField(property).GetValue(settings);
    }
}

[System.Serializable]
public class EditorValuesContainer
{
    // General
    public bool view3D = true;
    public int heightStep = 1;
    // Toolbar modes
    public SelectionDrag selectionDrag = SelectionDrag.Brush;
    public EditorMode editorMode = EditorMode.Height;
    public PrefabFilterFlag prefabFilterFlag = PrefabFilterFlag.All;
    // Toolbar switches
    public bool showHeightNum = false;
    // View
    public bool alwaysShowAxes = false;
    // Camera
    public bool orthoView      = false;
    public TransformData perspTransData = new TransformData(new Vector3(-2, 10, -2), Quaternion.Euler(45, 45, 0));
    public TransformData orthoTransData = new TransformData(new Vector3(-20, 22.45f, -20), Quaternion.Euler(30, 45, 0));

    public void CopyToOther(EditorValuesContainer other)
    {
        other.view3D = view3D;
        other.heightStep = heightStep;

        other.selectionDrag = selectionDrag;
        other.prefabFilterFlag = prefabFilterFlag;

        other.showHeightNum = showHeightNum;

        other.alwaysShowAxes = alwaysShowAxes;

        other.orthoView = orthoView;
        other.perspTransData = perspTransData;
        other.orthoTransData = orthoTransData;
    }
}

[System.Serializable]
public class SettingsContainer
{
    #if UNITY_WEBGL
    private const int defaultQuality = 0;
    private const JumpPadRender defaultJumpPadRender = JumpPadRender.Simple;
    #else
    private const int defaultQuality = 3;
    private const JumpPadRender defaultJumpPadRender = JumpPadRender.LightNParticles;
    #endif

    // General settings
    public bool uncappedHeight = false;
    public bool invertDragSelection = false;
    public Vector2Int resolution = new Vector2Int(1920, 1080);
    public bool fullscreen = true;
    // UI settings
    public bool bigCrosshair = false;
    public UIScalingMode uiScalingMode = UIScalingMode.IfBigger;
    public float uiScalingFactor = 1f;
    // Visual Settings
    public int quality = defaultQuality;
    public bool showDeathGrid = true;
    public bool showPrefabMesh = true;
    public bool columnHeightColor = false;
    public JumpPadRender jumpPadRender = defaultJumpPadRender;
    public Color hoveredColor3D = new Color(1f, 0.5f, 0f);
    public Color selectColor3D = Color.red;
    public Color negSelectColor3D = new Color(0f, 0.25f, 1f);
    public Color ghostingColor3D = new Color(1f, 0.8275f, 0f);
    public Color errorColor3D = Color.magenta;
    // 3D Camera settings
    public float cameraSensetivity = 2f;
    public float cameraSpeed = 4f;
    public float cameraSprintSpeed = 8f;
    public float fov = 80f;
    public float orthoSize = 8f;
    public bool relativeYMovement = true;

    public void CopyToOther(SettingsContainer other)
    {
        other.uncappedHeight = uncappedHeight;
        other.invertDragSelection = invertDragSelection;
        other.resolution = resolution;
        other.fullscreen = fullscreen;

        other.bigCrosshair = bigCrosshair;
        other.uiScalingMode = uiScalingMode;
        other.uiScalingFactor = uiScalingFactor;

        other.quality = quality;
        other.showDeathGrid = showDeathGrid;
        other.showPrefabMesh = showPrefabMesh;
        other.columnHeightColor = columnHeightColor;
        other.jumpPadRender = jumpPadRender;
        other.hoveredColor3D = hoveredColor3D;
        other.selectColor3D = selectColor3D;
        other.negSelectColor3D = negSelectColor3D;
        other.ghostingColor3D = ghostingColor3D;
        other.errorColor3D = errorColor3D;
        
        other.cameraSensetivity = cameraSensetivity;
        other.cameraSpeed = cameraSpeed;
        other.cameraSprintSpeed = cameraSprintSpeed;
        other.fov = fov;
        other.orthoSize = orthoSize;
        other.relativeYMovement = relativeYMovement;
    }
}