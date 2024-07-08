using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DialogWindow : MonoBehaviour
{
    public Text header;
    public Text description;
    public Button[] buttons = new Button[4];
    [Space]
    public CanvasGroup blockGroup;

    public static DialogWindow instance;

    private Text[] buttonTexts;

    void Awake()
    {
        instance = this;
        buttonTexts = new Text[buttons.Length];
        for (int i = 0; i < buttons.Length; i++)
        {
            buttonTexts[i] = buttons[i].gameObject.GetComponentInChildren<Text>();
        }
        gameObject.SetActive(false);
    }

    void OnEnable()
    {
        blockGroup.interactable = false;
    }
    void OnDisable()
    {
        blockGroup.interactable = true;
    }

    void DisableButton(int index) => buttons[index].gameObject.SetActive(false);
    void SetButtonData(int index, DialogWindowButton data)
    {
        Button btn = buttons[index];
        btn.gameObject.SetActive(true);
        btn.onClick.RemoveAllListeners();
        if (data.action != null)
            btn.onClick.AddListener(data.action);
        if (data.close) btn.onClick.AddListener(Close);
        buttonTexts[index].text = data.title;
    }

    public void Close()
    {
        gameObject.SetActive(false);
    }

    public void ShowIfClosed(string title, string description, DialogWindowButton button1) { if (!gameObject.activeSelf) Show(title, description, button1); }
    public void ShowIfClosed(string title, string description, DialogWindowButton button1, DialogWindowButton button2) { if (!gameObject.activeSelf) Show(title, description, button1, button2); }
    public void ShowIfClosed(string title, string description, DialogWindowButton button1, DialogWindowButton button2, DialogWindowButton button3) { if (!gameObject.activeSelf) Show(title, description, button1, button2, button3); }
    public void ShowIfClosed(string title, string description, DialogWindowButton button1, DialogWindowButton button2, DialogWindowButton button3, DialogWindowButton button4) { if (!gameObject.activeSelf) Show(title, description, button1, button2, button3, button4); }

    public void Show(string title, string description, DialogWindowButton button1)
    {
        ColorPickerWindow.instance.Close();
        header.text = title;
        this.description.text = description;
        SetButtonData(0, button1);
        DisableButton(1);
        DisableButton(2);
        DisableButton(3);
        gameObject.SetActive(true);
    }
    public void Show(string title, string description, DialogWindowButton button1, DialogWindowButton button2)
    {
        ColorPickerWindow.instance.Close();
        header.text = title;
        this.description.text = description;
        SetButtonData(0, button1);
        SetButtonData(1, button2);
        DisableButton(2);
        DisableButton(3);
        gameObject.SetActive(true);
    }
    public void Show(string title, string description, DialogWindowButton button1, DialogWindowButton button2, DialogWindowButton button3)
    {
        ColorPickerWindow.instance.Close();
        header.text = title;
        this.description.text = description;
        SetButtonData(0, button1);
        SetButtonData(1, button2);
        SetButtonData(2, button3);
        DisableButton(3);
        gameObject.SetActive(true);
    }
    public void Show(string title, string description, DialogWindowButton button1, DialogWindowButton button2, DialogWindowButton button3, DialogWindowButton button4)
    {
        ColorPickerWindow.instance.Close();
        header.text = title;
        this.description.text = description;
        SetButtonData(0, button1);
        SetButtonData(1, button2);
        SetButtonData(2, button3);
        SetButtonData(3, button4);
        gameObject.SetActive(true);
    }
    public async Task<int> ShowAsync(string title, string description, string button1Label)
    {
        ColorPickerWindow.instance.Close();
        gameObject.SetActive(true);
        header.text = title;
        this.description.text = description;
        bool btn1Pressed = false;
        buttonTexts[0].text = button1Label;
        buttons[0].gameObject.SetActive(true);
        buttons[0].onClick.RemoveAllListeners();
        buttons[0].onClick.AddListener(() => btn1Pressed = true);
        DisableButton(1);
        DisableButton(2);
        DisableButton(3);
        var task1 = Task.Run(async () => { while (!btn1Pressed) await Task.Yield(); });
        await task1;
        Close();
        return 1;
    }
    public async Task<int> ShowAsync(string title, string description, string button1Label, string button2Label)
    {
        ColorPickerWindow.instance.Close();
        gameObject.SetActive(true);
        header.text = title;
        this.description.text = description;
        bool btn1Pressed = false;
        bool btn2Pressed = false;
        buttonTexts[0].text = button1Label;
        buttonTexts[1].text = button2Label;
        buttons[0].gameObject.SetActive(true);
        buttons[1].gameObject.SetActive(true);
        buttons[0].onClick.RemoveAllListeners();
        buttons[1].onClick.RemoveAllListeners();
        buttons[0].onClick.AddListener(() => btn1Pressed = true);
        buttons[1].onClick.AddListener(() => btn2Pressed = true);
        DisableButton(2);
        DisableButton(3);
        Task[] tasks = new Task[2];
        tasks[0] = Task.Run(async () => { while (!btn1Pressed) await Task.Yield(); });
        tasks[1] = Task.Run(async () => { while (!btn2Pressed) await Task.Yield(); });
        var whenAny = await Task.WhenAny(tasks);
        Close();
        return whenAny.Id;
    }
    public async Task<int> ShowAsync(string title, string description, string button1Label, string button2Label, string button3Label)
    {
        ColorPickerWindow.instance.Close();
        gameObject.SetActive(true);
        header.text = title;
        this.description.text = description;
        bool btn1Pressed = false;
        bool btn2Pressed = false;
        bool btn3Pressed = false;
        buttonTexts[0].text = button1Label;
        buttonTexts[1].text = button2Label;
        buttonTexts[2].text = button3Label;
        buttons[0].gameObject.SetActive(true);
        buttons[1].gameObject.SetActive(true);
        buttons[2].gameObject.SetActive(true);
        buttons[0].onClick.RemoveAllListeners();
        buttons[1].onClick.RemoveAllListeners();
        buttons[2].onClick.RemoveAllListeners();
        buttons[0].onClick.AddListener(() => btn1Pressed = true);
        buttons[1].onClick.AddListener(() => btn2Pressed = true);
        buttons[2].onClick.AddListener(() => btn3Pressed = true);
        DisableButton(3);
        Task[] tasks = new Task[3];
        tasks[0] = Task.Run(async () => { while (!btn1Pressed) await Task.Yield(); });
        tasks[1] = Task.Run(async () => { while (!btn2Pressed) await Task.Yield(); });
        tasks[2] = Task.Run(async () => { while (!btn3Pressed) await Task.Yield(); });
        var whenAny = await Task.WhenAny(tasks);
        Close();
        return whenAny.Id;
    }
    public async Task<int> ShowAsync(string title, string description, string button1Label, string button2Label, string button3Label, string button4Label)
    {
        ColorPickerWindow.instance.Close();
        gameObject.SetActive(true);
        header.text = title;
        this.description.text = description;
        bool btn1Pressed = false;
        bool btn2Pressed = false;
        bool btn3Pressed = false;
        bool btn4Pressed = false;
        buttonTexts[0].text = button1Label;
        buttonTexts[1].text = button2Label;
        buttonTexts[2].text = button3Label;
        buttonTexts[3].text = button4Label;
        buttons[0].gameObject.SetActive(true);
        buttons[1].gameObject.SetActive(true);
        buttons[2].gameObject.SetActive(true);
        buttons[3].gameObject.SetActive(true);
        buttons[0].onClick.RemoveAllListeners();
        buttons[1].onClick.RemoveAllListeners();
        buttons[2].onClick.RemoveAllListeners();
        buttons[3].onClick.RemoveAllListeners();
        buttons[0].onClick.AddListener(() => btn1Pressed = true);
        buttons[1].onClick.AddListener(() => btn2Pressed = true);
        buttons[2].onClick.AddListener(() => btn3Pressed = true);
        buttons[3].onClick.AddListener(() => btn4Pressed = true);
        Task[] tasks = new Task[4];
        tasks[0] = Task.Run(async () => { while (!btn1Pressed) await Task.Yield(); });
        tasks[1] = Task.Run(async () => { while (!btn2Pressed) await Task.Yield(); });
        tasks[2] = Task.Run(async () => { while (!btn3Pressed) await Task.Yield(); });
        tasks[3] = Task.Run(async () => { while (!btn4Pressed) await Task.Yield(); });
        var whenAny = await Task.WhenAny(tasks);
        Close();
        return whenAny.Id;
    }
}

public struct DialogWindowButton
{
    public string title;
    public UnityAction action;
    public bool close;

    public DialogWindowButton(string title, UnityAction action, bool close = true)
    {
        this.title = title;
        this.action = action;
        this.close = close;
    }
}