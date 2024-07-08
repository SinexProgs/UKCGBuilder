using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TabSwitch : MonoBehaviour
{
    public int CurrentTab { get { return _currentTab; } set { int x = mod(value, tabs.Length); if (x == _currentTab) return; _currentTab = value; SyncTabs(); } }
    private int _currentTab;
    public GameObject[] tabs = new GameObject[1];
    public Toggle[] buttons = new Toggle[1];

    void Awake()
    {
        for (int i = 0; i < buttons.Length; i++)
        {
            int n = i;
            buttons[i].onValueChanged.AddListener(x => SwitchToTabEvent(x, n));
        }
    }

    void OnEnable()
    {
        buttons[0].isOn = true;
        if (_currentTab == 0) SyncTabs();
        CurrentTab = 0;
    }

    public void SwitchToTab(int tab)
    {
        CurrentTab = tab;
    }
    public void NextTab()
    {
        CurrentTab++;
    }
    public void PrevTab()
    {
        CurrentTab--;
    }

    public void SwitchToTabEvent(bool toggleValue, int tab)
    {
        if (toggleValue) SwitchToTab(tab);
    }

    public void SyncTabs()
    {
        for (int i = 0; i < tabs.Length; i++)
        {
            tabs[i].SetActive(CurrentTab == i);
        }
    }

    int mod(int x, int m)
    {
        return (x % m + m) % m;
    }
}
