using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class NoPatternWindow : MonoBehaviour
{
    public GameObject target;
    [Space]
    public Button closeButton;
    public Button quitButton;

    void Start()
    {
        target ??= transform.GetChild(0).gameObject;
        closeButton.onClick.AddListener(Close);
        quitButton.onClick.AddListener(Quit);
    }

    void Quit()
    {
        var dialogBtn1 = new DialogWindowButton("Yes", SessionManager.instance.QuitApp);
        var dialogBtn2 = new DialogWindowButton("No", null);
        DialogWindow.instance.Show("Quit", "Are you sure you want to quit?", dialogBtn1, dialogBtn2);
    }
    
    public void Open() => target.SetActive(true);
    public void Close() => target.SetActive(false);

    bool prevPatternOpened = false;
    
    void Update()
    {
        var session = SessionManager.instance;
        if (session.patternOpened != prevPatternOpened)
        {
            prevPatternOpened = session.patternOpened;
            target.SetActive(!session.patternOpened);
        }
    }
}
