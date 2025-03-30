using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIBindingLine : MonoBehaviour
{
    public Text label;
    public BindingButton key1Button;
    public BindingButton key2Button;
    public BindingButton key3Button;
    public Button resetButton;
    public Button clearButton;

    private Binding bind;
    private Keys currentKeys;
    private int editingKey;

    private int pressFrame;
    
    public static UnityAction onBindsRevert;
    public static UnityAction onBindsApply;
    public static UnityAction onBindsSync;
    public static UIBindingLine listeningLine;

    public void SetBinding(Binding binding, string name)
    {
        label.text = name;
        bind = binding;
        currentKeys = bind.keys;
        key1Button.button.onClick.AddListener(() => KeyButtonPressed(1));
        key1Button.SetBindLine(this, 1);
        key2Button.button.onClick.AddListener(() => KeyButtonPressed(2));
        key2Button.SetBindLine(this, 2);
        key3Button.button.onClick.AddListener(() => KeyButtonPressed(3));
        key3Button.SetBindLine(this, 3);
        resetButton.onClick.AddListener(ResetBind);
        clearButton.onClick.AddListener(ClearBind);
        onBindsApply += ApplyBinds;
        onBindsSync += SyncKeys;
        SettingsManager.onControlsLoaded.AddListener(UpdateButtons);
    }

    void KeyButtonPressed(int num)
    {
        pressFrame = Time.frameCount;
        if (listeningLine != this)
        {
            if (listeningLine)
            {
                var lastLine = listeningLine;
                listeningLine = this;
                lastLine.UpdateButtons();
            }
            else
                listeningLine = this;
            
            editingKey = num;
        }
        else
        {
            /*if (editingKey == num)
            {
                listeningLine = null;
            }
            else*/
            {
                editingKey = num;
            }
        }
        UpdateButtons();
    }
    
    void ResetBind()
    {
        currentKeys = bind.origKeys;
        onBindsRevert += RevertBinds;
        StopEditingIfThis();
        UpdateButtons();
    }
    void ClearBind()
    {
        currentKeys.Clear();
        onBindsRevert += RevertBinds;
        StopEditingIfThis();
        UpdateButtons();
    }

    void StopEditingIfThis()
    {
        if (listeningLine == this)
        {
            listeningLine = null;
        }
    }
    
    void RevertBinds()
    {
        currentKeys = bind.keys;
        onBindsRevert -= RevertBinds;
        UpdateButtons();
    }
    void ApplyBinds()
    {
        bind.keys = currentKeys;
    }

    void SyncKeys()
    {
        currentKeys = bind.keys;
        UpdateButtons();
    }

    public void ClearKey(int keyNum)
    {
        switch (keyNum)
        {
            case 1: currentKeys.key1 = KeyCode.None; break;
            case 2: currentKeys.key2 = KeyCode.None; break;
            case 3: currentKeys.key3 = KeyCode.None; break;
        }
        currentKeys.CloseGaps();
        onBindsRevert += RevertBinds;
        UpdateButtons();
    }
    public void SetKey(int keyNum, KeyCode key)
    {
        switch (keyNum)
        {
            case 1: currentKeys.key1 = key; break;
            case 2: currentKeys.key2 = key; break;
            case 3: currentKeys.key3 = key; break;
        }
        onBindsRevert += RevertBinds;
        UpdateButtons();
    }
    public void SetKeyNoUpdate(int keyNum, KeyCode key)
    {
        switch (keyNum)
        {
            case 1: currentKeys.key1 = key; break;
            case 2: currentKeys.key2 = key; break;
            case 3: currentKeys.key3 = key; break;
        }
        onBindsRevert += RevertBinds;
    }
    KeyCode GetKey(int keyNum)
    {
        return keyNum switch
        {
            1 => currentKeys.key1,
            2 => currentKeys.key2,
            3 => currentKeys.key3,
            _ => KeyCode.None
        };
    }

    void UpdateButtons()
    {
        const string listeningText = "...";
        int boundKeys = currentKeys.GetAmountOfBoundKeys();
        //key1Button.button.interactable = boundKeys >= 0;
        //key2Button.button.interactable = boundKeys >= 1;
        //key3Button.button.interactable = boundKeys >= 2;
        key1Button.gameObject.SetActive(boundKeys >= 0);
        key2Button.gameObject.SetActive(boundKeys >= 1);
        key3Button.gameObject.SetActive(boundKeys >= 2);

        if (listeningLine != this)
        {
            key1Button.label.text = currentKeys.key1.ToKeyName(true);
            key2Button.label.text = currentKeys.key2.ToKeyName(true);
            key3Button.label.text = currentKeys.key3.ToKeyName(true);
        }
        else
        {
            key1Button.label.text = editingKey == 1 ? listeningText : currentKeys.key1.ToKeyName(true);
            key2Button.label.text = editingKey == 2 ? listeningText : currentKeys.key2.ToKeyName(true);
            key3Button.label.text = editingKey == 3 ? listeningText : currentKeys.key3.ToKeyName(true);
        }
        resetButton.gameObject.SetActive(currentKeys != bind.origKeys);
    }

    void Update()
    {
        if (listeningLine == this)
        {
            if (Input.anyKeyDown)
            {
                KeyCode pressed = GetPressedButton();
                if (pressed != KeyCode.None)
                {
                    SetKeyNoUpdate(editingKey, pressed);
                    editingKey++;
                    if (editingKey > 3)
                    {
                        listeningLine = null;
                    }
                    UpdateButtons();
                }
            }
            var editingKeyCode = GetKey(editingKey - 1);
            if (Time.frameCount != pressFrame && editingKeyCode != KeyCode.None && Input.GetKeyUp(editingKeyCode))
            {
                listeningLine = null;
                UpdateButtons();
            }
        }
    }

    KeyCode GetPressedButton()
    {
        KeyCode pressed = KeyCode.None;
        for (int i = 0; i < KeyCodeExtensions.AllowedKeyCodeIndexes; i++)
        {
            var key = KeyCodeExtensions.GetAllowedByIndex(i);
            if (Input.GetKeyDown(key))
            {
                pressed = key;
                break;
            }
        }
        return pressed;
    }
}
