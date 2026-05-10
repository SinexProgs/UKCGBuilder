using System;
using System.Collections;
using System.Collections.Generic;
using SinexProgs.Helpers;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class Toolbar : MonoBehaviour
{
    public Slider heightStepSlider;
    public Button heightStepMinus;
    public Button heightStepPlus;
    //public FlagsDropdown prefabFilterDropdown;
    public Toggle showHeightNumToggle;
    public Dropdown selectionDragDropdown;
    public Toggle[] modesToggles;
    public Button editCellsButton;
    public Text editCellsLabel;
    [Space]
    public Button captureModeButton;
    public Image captureModeIcon;
    public Sprite captureModeFullSprite;
    public Sprite captureModeCursorSprite;
    [Space]
    public Button cameraProjButton;
    public Image cameraProjIcon;
    public Sprite cameraProjPerspSprite;
    public Sprite cameraProjOrthoSprite;
    [Space]
    public Button resetCamPosButton;
    [Space]
    public ContextMenuCatalog selectMenuCatalog;
    [Space]
    public FloodFillInfo floodFillInfo;

    public static Toolbar instance;

    public static UnityAction<PrefabFilterFlag> onPrefabFilterChanged;

    void Awake()
    {
        instance = this;
    }

    int selectMenuFloodFillIndex;
    
    void Start()
    {
        SettingsManager.onValuesLoaded.AddListener(UpdateData);
        UpdateData(SettingsManager.values);

        heightStepSlider.onValueChanged.AddListener(x => GetValues().heightStep = Mathf.RoundToInt(x));
        heightStepMinus.onClick.AddListener(() => heightStepSlider.value -= 1f);
        heightStepPlus.onClick.AddListener(() => heightStepSlider.value += 1f);
        //prefabFilterDropdown.onValueChanged.AddListener(x => GetValues().prefabFilterFlag = (PrefabFilterFlag)x);
        showHeightNumToggle.onValueChanged.AddListener(x => GetValues().showHeightNum = x);
        selectionDragDropdown.onValueChanged.AddListener(x => GetValues().selectionDrag = (SelectionDrag)x);
        for (int i = 0; i < modesToggles.Length; i++)
        {
            EditorMode mode = (EditorMode)i;
            modesToggles[i].onValueChanged.AddListener(x => { if (x) { GetValues().editorMode = mode; } });
        }
        editCellsButton.onClick.AddListener(() => EditCellsWindow.instance.Open());
        
        captureModeButton.onClick.AddListener(() => Camera3DController.instance.fullCaptureMode.Invert());
        cameraProjButton.onClick.AddListener(() => Camera3DController.instance.ToggleOrtho());
        resetCamPosButton.onClick.AddListener(() => Camera3DController.instance.ResetCurrentView());

        int count = selectMenuCatalog.itemDatas.Count;
        for (int i = 0; i < count; i++)
        {
            if (selectMenuCatalog.itemDatas[i].name == floodFillInfo.heightModeText)
            {
                selectMenuFloodFillIndex = i;
                break;
            }
        }
    }

    static EditorValuesContainer GetValues()
    {
        return SettingsManager.values;
    }

    SelectionDrag prevSelectionDrag;
    EditorMode prevEditorMode;
    PrefabFilterFlag prevPrefabFilter;
    int prevSelCells = -1;
    bool prevFullCapture;
    bool prevOrtho;
    void Update()
    {
        var values = SettingsManager.values;
        int heightStepChange = AdvancedHotkeys.HeightStepChange;
        if (heightStepChange != 0)
        {
            heightStepSlider.value += heightStepChange;
            ChangeHighlighter.Trigger(heightStepChange > 0 ? "HeightStepChange+" : "HeightStepChange-");
        }
        AdvancedHotkeys.SetEditorMode(ref values.editorMode);
        AdvancedHotkeys.SetBrush(ref values.selectionDrag);
        if (prevSelectionDrag != values.selectionDrag)
        {
            prevSelectionDrag = values.selectionDrag;
            selectionDragDropdown.value = (int)values.selectionDrag;
            ChangeHighlighter.Trigger(selectionDragDropdown);
        }
        if (prevEditorMode != values.editorMode)
        {
            prevEditorMode = values.editorMode;
            Toggle chosenToggle = modesToggles[(int)values.editorMode];
            chosenToggle.isOn = true;
            ChangeHighlighter.Trigger(chosenToggle);
            var option = selectionDragDropdown.options[(int)SelectionDrag.FloodFill];
            var catalog = selectMenuCatalog.itemDatas[selectMenuFloodFillIndex];
            if (values.editorMode == EditorMode.Height)
            {
                option.text = floodFillInfo.heightModeText;
                option.image = floodFillInfo.heightModeIcon;
                catalog.name = floodFillInfo.heightModeText;
                catalog.icon = floodFillInfo.heightModeIcon;
            }
            else
            {
                option.text = floodFillInfo.prefabModeText;
                option.image = floodFillInfo.prefabModeIcon;
                catalog.name = floodFillInfo.prefabModeText;
                catalog.icon = floodFillInfo.prefabModeIcon;
            }
            selectionDragDropdown.RefreshShownValue();
        }
        if (prevPrefabFilter != values.prefabFilterFlag)
        {
            prevPrefabFilter = values.prefabFilterFlag;
            onPrefabFilterChanged?.Invoke(values.prefabFilterFlag);
            //prefabFilterDropdown.value = (int)values.prefabFilterFlag;
        }
        
        int curSelCells = ColumnData.AmountOfSubscribedForChanges;
        if (prevSelCells != curSelCells)
        {
            prevSelCells = curSelCells;
            if (curSelCells > 0)
            {
                editCellsLabel.text = $"Edit ({curSelCells.ToString()})";
                editCellsButton.gameObject.SetActive(true);
            }
            else
                editCellsButton.gameObject.SetActive(false);
        }
        
        var camera = Camera3DController.instance;
        if (prevFullCapture != camera.fullCaptureMode)
        {
            prevFullCapture = camera.fullCaptureMode;
            captureModeIcon.sprite = camera.fullCaptureMode ? captureModeCursorSprite : captureModeFullSprite;
        }
        if (prevOrtho != camera.orthoView)
        {
            prevOrtho = camera.orthoView;
            cameraProjIcon.sprite = camera.orthoView ? cameraProjOrthoSprite : cameraProjPerspSprite;
        }
    }

    public void UpdateData(EditorValuesContainer values)
    {
        heightStepSlider.value = values.heightStep;
        //prefabFilterDropdown.value = (int)values.prefabFilterFlag;
        showHeightNumToggle.isOn = values.showHeightNum;
        selectionDragDropdown.value = (int)values.selectionDrag;
        for (int i = 0; i < modesToggles.Length; i++)
        {
            int mode = (int)values.editorMode;
            modesToggles[i].isOn = i == mode;
        }
    }

    [Serializable]
    public struct FloodFillInfo
    {
        public string heightModeText;
        public Sprite heightModeIcon;
        public string prefabModeText;
        public Sprite prefabModeIcon;

        /*public FloodFillInfo()
        {
            heightModeText = "Magic Wand";
            prefabModeText = "Bucket Fill";

            heightModeIcon = null;
            prefabModeIcon = null;
        }*/
    }
}
