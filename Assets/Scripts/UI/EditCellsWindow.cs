using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class EditCellsWindow : MonoBehaviour
{
    public Text title;
    public Dropdown prefabDD;
    public Toggle prefabOn;
    public InputField heightIF;
    public InputFieldIntegerValidator heightIFV;
    public Toggle heightOverwriteMode;
    public Toggle heightRelativeMode;
    public Toggle heightOn;
    public Button cancelButton;
    public Button applyButton;

    public static EditCellsWindow instance;

    void Awake()
    {
        instance = this;

        prefabOn.onValueChanged.AddListener(x => { prefabDD.interactable = x; CheckIfAnyIsEnabled(); });
        heightOn.onValueChanged.AddListener(x => { heightIF.interactable = x; heightOverwriteMode.interactable = x; heightRelativeMode.interactable = x; CheckIfAnyIsEnabled(); });

        //heightIF.onValueChanged.AddListener(VerifyHeightText);
        heightIF.onValueChanged.AddListener(SyncClampOnValidator);
        heightOverwriteMode.onValueChanged.AddListener(x => { if (x) OnHeightModeChanged(false); });
        heightRelativeMode.onValueChanged.AddListener(x => { if (x) OnHeightModeChanged(true); });

        cancelButton.onClick.AddListener(Cancel);
        applyButton.onClick.AddListener(Apply);

        gameObject.SetActive(false);
    }
    void CheckIfAnyIsEnabled()
    {
        applyButton.interactable = (prefabOn.isOn || heightOn.isOn) && ColumnData.AmountOfSubscribedForChanges > 0;
    }

    bool relativeMode = false;

    int overwriteValue = 0;
    int relativeValue = 0;

    void OnHeightModeChanged(bool relative)
    {
        relativeMode = relative;
        if (relative)
        {
            overwriteValue = int.Parse(heightIF.text);
            heightIF.text = relativeValue.ToString();
        }
        else
        {
            relativeValue = int.Parse(heightIF.text);
            heightIF.text = overwriteValue.ToString();
        }
    }

    int prevCellsAmount = -1;
    //StringBuilder titleSB = new StringBuilder();

    void LateUpdate()
    {
        if (prevCellsAmount != ColumnData.AmountOfSubscribedForChanges)
        {
            prevCellsAmount = ColumnData.AmountOfSubscribedForChanges;
            /*titleSB.Append("Edit Cells (");
            titleSB.Append(prevCellsAmount);
            titleSB.Append(')');
            title.text = titleSB.ToString();
            titleSB.Clear();*/
            title.text = $"Edit Cells ({prevCellsAmount.ToString()})";
            CheckIfAnyIsEnabled();
        }
    }

    public void Open(CellPrefab prefab, int height)
    {
        prefabDD.value = prefab.GetPrefabOrderNumber();
        prefabOn.isOn = SettingsManager.values.editorMode == EditorMode.Prefab;
        heightIF.text = height.ToString();
        relativeMode = false;
        heightOverwriteMode.SetIsOnWithoutNotify(true);
        heightRelativeMode.SetIsOnWithoutNotify(false);
        overwriteValue = height;
        relativeValue = 0;
        heightOn.isOn = SettingsManager.values.editorMode == EditorMode.Height;
        gameObject.SetActive(true);
        transform.SetSiblingIndex(1);
    }

    public void Open()
    {
        var firstCell = ColumnData.FirstSelected.cellData;
        Open(firstCell.prefab, firstCell.height);
    }

    void SyncClampOnValidator(string value)
    {
        bool clamp = !SettingsManager.settings.uncappedHeight;
        heightIFV.clampMin = clamp;
        heightIFV.clampMax = clamp;
    }
    
    void VerifyHeightText(string value)
    {
        if (string.IsNullOrEmpty(value)) heightIF.text = "0";
        else
        {
            if (value.Length > 1 && value.StartsWith('0'))
                value = value.TrimStart('0');
            if (!value.StartsWith('-') || value.Length > 1)
            {
                int height = int.Parse(value);
                int heightClamp = 50;
                if (relativeMode) heightClamp *= 2;
                if (!SettingsManager.settings.uncappedHeight) height = Mathf.Clamp(height, -heightClamp, heightClamp);
                heightIF.text = height.ToString();
            }
            else
            {
                heightIF.text = value;
            }
        }
    }

    public void Apply()
    {
        if (heightOn.isOn)
        {
            if (relativeMode)
                SessionManager.ApplyChanges(CellChange.HeightAddChange(int.Parse(heightIF.text)));
            else
                SessionManager.ApplyChanges(CellChange.HeightSetChange(int.Parse(heightIF.text)));
        }
        if (prefabOn.isOn)
            SessionManager.ApplyChanges(CellChange.PrefabChange(StaticEditorFunctions.GetPrefabFromNum(prefabDD.value)));
        UndoSystem.StartNewRecord();
        Cancel();
    }
    public void Cancel()
    {
        gameObject.SetActive(false);
    }
}
