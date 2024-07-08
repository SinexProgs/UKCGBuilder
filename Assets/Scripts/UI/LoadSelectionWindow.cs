using UnityEngine;
using UnityEngine.UI;

public class LoadSelectionWindow : MonoBehaviour
{
    public Toggle[] maskModeToggle = new Toggle[4];
    public Button cancelButton;
    public Button applyButton;

    public static LoadSelectionWindow instance;

    void Awake()
    {
        instance = this;
    }
    
    void Start()
    {
        cancelButton.onClick.AddListener(Close);
        applyButton.onClick.AddListener(LoadSelection);
        
        gameObject.SetActive(false);
    }
    
    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetSiblingIndex(1);
    }
    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void LoadSelection()
    {
        ColumnData.LoadSelectionMode mode = default;
        for (int i = 0; i < 4; i++)
        {
            if (maskModeToggle[i].isOn)
            {
                mode = (ColumnData.LoadSelectionMode)i;
            }
        }
        ColumnData.LoadSelection(mode);
        Close();
    }
}