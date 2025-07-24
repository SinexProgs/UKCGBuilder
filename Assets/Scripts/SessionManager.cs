using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SFB;
using System;
using UnityEngine.Events;
using System.IO;
using System.Runtime.InteropServices;
using SinexProgs.Helpers;
using UnityEngine.EventSystems;

public class SessionManager : MonoBehaviour
{
    public bool patternOpened = false;
    public bool patternHasSave = false;
    public bool patternModified = false;
    [Space]
    public CellData[,] currentPattern;
    public string lastPath = "";
    public string lastFileName = "";
    [Space]
    public bool view3D = true;
    public UnityAction<CellChange> cellChangeAction;
    public UnityAction<bool> onPatternStateChanged;

    public static SessionManager instance;

    void Awake()
    {
        instance = this;
        CreateEmptyPattern();
        Application.wantsToQuit += AllowToCloseApp;
    }

    void OnDestroy()
    {
        Application.wantsToQuit -= AllowToCloseApp;
    }

    void Update()
    {
        if (Hotkeys.OpenPattern.IsDown())
        {
            OpenPattern();
        }
        if (Hotkeys.SavePattern.IsDown())
        {
            SavePattern();
        }
        if (Hotkeys.CreateNew.IsDown())
        {
            CreateNew();
        }
        if (Hotkeys.Undo.IsDown())
        {
            UndoSystem.Undo();
        }
        if (Hotkeys.Redo.IsDown())
        {
            UndoSystem.Redo();
        }

        if (view3D)
        {
            Camera3DController cam3D = Camera3DController.instance;
            if ((cam3D.fullCaptureMode && (Hotkeys.DisableFullCapture.IsDown() || Hotkeys.ToggleFullCapture.IsDown())) ||
                (!cam3D.fullCaptureMode && Hotkeys.ToggleFullCapture.IsDown()) || (cam3D.fullCaptureMode && Cursor.lockState != CursorLockMode.Locked))
            {
                cam3D.fullCaptureMode.Invert();
            }
        }
    }

    void CreateEmptyPattern()
    {
        UndoSystem.ClearAll();
        currentPattern = new CellData[16, 16];
        for (int x = 0; x < 16; x++)
        {
            for (int y = 0; y < 16; y++)
            {
                currentPattern[x, y] = new CellData(x, y);
            }
        }
    }

    public void MakeModified()
    {
        if (patternOpened)
            patternModified = true;
    }

    public void UnsavedQuitDialog(UnityAction continueAction)
    {
        var btn1 = new DialogWindowButton("Save", SaveAndContinue);
        var btn2 = new DialogWindowButton("Don't Save", continueAction);
        var btn3 = new DialogWindowButton("Cancel", null);
        DialogWindow.instance.Show("Unsaved changes", "You have made changes. Do you want to save them before proceeding?", btn1, btn2, btn3);
        void SaveAndContinue()
        {
            if (SavePattern()) continueAction.Invoke();
        }
    }

    public void CreateNew()
    {
        if (patternOpened && patternModified)
        {
            UnsavedQuitDialog(Continue);
        }
        else
        {
            Continue();
        }
        void Continue()
        {
            CreateEmptyPattern();
            lastPath = "";
            lastFileName = "";
            patternOpened = true;
            patternHasSave = false;
            patternModified = false;
            UpdateView();
            UndoSystem.ClearAll();
        }
        onPatternStateChanged?.Invoke(true);
    }
    public void ClosePattern()
    {
        if (patternOpened && patternModified)
        {
            UnsavedQuitDialog(Continue);
        }
        else
        {
            Continue();
        }
        void Continue()
        {
            CreateEmptyPattern();
            lastPath = "";
            lastFileName = "";
            patternOpened = false;
            patternHasSave = false;
            patternModified = false;
            UpdateView();
            UndoSystem.ClearAll();
        }
        onPatternStateChanged?.Invoke(false);
    }

    public void QuitApp()
    {
        if (AllowToCloseApp())
        {
            Application.Quit();
        }
    }

    public void OpenPattern()
    {
        if (patternOpened && patternModified)
        {
            UnsavedQuitDialog(OpenSelectPattern);
        }
        else
        {
            OpenSelectPattern();
        }
        onPatternStateChanged?.Invoke(true);
    }

    bool AllowToCloseApp() => AllowToCloseApp(false);
    bool AllowToCloseApp(bool dontQuit)
    {
        if (patternOpened && patternModified)
        {
            UnsavedQuitDialog(dontQuit ? ClosePattern : QuitFunc);
            return false;
        }
        return true;

        void QuitFunc()
        {
            patternModified = false;
            Application.Quit();
        }
    }

#if !UNITY_WEBGL || UNITY_EDITOR
    void OpenSelectPattern()
    {
        var paths = StandaloneFileBrowser.OpenFilePanel("Open Cyber Grind Pattern", "", "cgp", false);
        if (paths.Length > 0)
        {
            string path = paths[0];
            PatternIOFunctions.LoadPattern(currentPattern, path);
            UpdateView();
            patternOpened = true;
            patternHasSave = true;
            lastFileName = Path.GetFileName(path);
            lastPath = Path.GetDirectoryName(path);
            UndoSystem.ClearAll();
        }
    }
    public bool SavePattern()
    {
        if (!patternOpened) return false;
        if (!patternHasSave) { return SaveAsPattern(); }
        string path = Path.Combine(lastPath, lastFileName);
        if (!string.IsNullOrEmpty(path))
        {
            PatternIOFunctions.SavePattern(currentPattern, path);
            patternModified = false;
            return true;
        }
        return false;
    }
    public bool SaveAsPattern()
    {
        if (!patternOpened) return false;
        string fileName = patternHasSave ? lastFileName : ("pattern_" + DateTime.Now.ToString($"dd-MM-yyyy_HH-mm-ss") + ".cgp");
        string prevPath = patternHasSave ? lastPath : "";
        var path = StandaloneFileBrowser.SaveFilePanel("Save Cyber Grind Pattern", prevPath, fileName, "cgp");
        if (!string.IsNullOrEmpty(path))
        {
            PatternIOFunctions.SavePattern(currentPattern, path);
            patternHasSave = true;
            lastFileName = Path.GetFileName(path);
            lastPath = Path.GetDirectoryName(path);
            patternModified = false;
            return true;
        }
        return false;
    }
#else
    [DllImport("__Internal")]
    private static extern void InitializeEditor(string gameObjectName, string methodName);
    [DllImport("__Internal")]
    private static extern void SetUnsavedChangesState(bool state);

    void Start()
    {
        InitializeEditor(gameObject.name, nameof(WebGLTryToExit));
        if (Application.isMobilePlatform)
            DialogWindow.instance.Show("Mobile Warning", "UKCGBuilder doesn't support mobile devices. The program will be barely usable.", new DialogWindowButton("Continue", null, true));
    }

    private bool prevHasUnsavedChanges = false;
    void LateUpdate()
    {
        bool hasUnsavedChanges = patternOpened && patternModified;
        if (hasUnsavedChanges != prevHasUnsavedChanges)
        {
            prevHasUnsavedChanges = hasUnsavedChanges;
            SetUnsavedChangesState(hasUnsavedChanges);
        }
    }

    public void WebGLTryToExit()
    {
        SettingsManager.SaveValues();
        AllowToCloseApp(true);
    }

    public void WebGLLoadFile(string url)
    {
        StartCoroutine(PatternIOFunctionsWebGL.LoadPattern(currentPattern, url, WebGLSetOpenLoadingState, OnLoaded));

        void OnLoaded()
        {
            UpdateView();
            patternOpened = true;
            patternHasSave = true;
            UndoSystem.ClearAll();
            lastFileName = Path.GetFileName(url);
            lastPath = Path.GetDirectoryName(url);
        }
    }
    void WebGLSetOpenLoadingState(bool loading)
    {
        if (loading)
            TextMonologWindow.instance.DisplayTextInstant("LOADING PATTERN...", 69);
        else
            TextMonologWindow.instance.HideText();
    }
    void OpenSelectPattern()
    {
        PatternIOFunctionsWebGL.OpenPatternPanel(gameObject, nameof(WebGLLoadFile), ".cgp");
    }

    public void WebGLFileSaved()
    {
        patternHasSave = true;
        patternModified = false;
        PatternIOHelpers.DisplaySavedMessage();
    }
    public bool SavePattern()
    {
        return SaveAsPattern();
    }
    public bool SaveAsPattern()
    {
        if (!patternOpened) return false;
        string fileName = patternHasSave ? lastFileName : ("pattern_" + DateTime.Now.ToString($"dd-MM-yyyy_HH-mm-ss") + ".cgp");
        PatternIOFunctionsWebGL.SavePattern(currentPattern, gameObject, nameof(WebGLFileSaved), fileName);
        return false;
    }
#endif
    
    public void SavePatternVoid() => SavePattern();
    public void SaveAsPatternVoid() => SaveAsPattern();

    public void RunULTRAKILL()
    {
        Application.OpenURL("steam://rungameid/1229490");
    }
    public void OpenULTRAKILLPage()
    {
        Application.OpenURL("devilmayquake.com");
    }

    public void UpdateView()
    {
        PatternBuilder3D.instance.UpdateData();
    }
    public static void ApplyChanges(CellChange change)
    {
        if (instance.cellChangeAction != null)
            instance.cellChangeAction.Invoke(change);
        ColumnData.SyncronizeAll();
        if (change.type != CellChange.ChangeType.Unselect)
            SessionManager.instance.MakeModified();
    }
}

public struct CellChange
{
    public enum ChangeType { HeightSet, HeightAdd, Prefab, Unselect }
    public ChangeType type;
    public int heightValue;
    public CellPrefab prefabValue;

    public CellChange(ChangeType type, int height, CellPrefab prefab)
    {
        this.type = type;
        this.heightValue = height;
        this.prefabValue = prefab;
    }

    public static CellChange HeightSetChange(int setValue)
    {
        return new CellChange(ChangeType.HeightSet, setValue, CellPrefab.None);
    }
    public static CellChange HeightAddChange(int addValue)
    {
        return new CellChange(ChangeType.HeightAdd, addValue, CellPrefab.None);
    }
    public static CellChange PrefabChange(CellPrefab setValue)
    {
        return new CellChange(ChangeType.Prefab, 0, setValue);
    }
    public static CellChange UnselectChange => new CellChange(ChangeType.Unselect, 0, CellPrefab.None);
}
