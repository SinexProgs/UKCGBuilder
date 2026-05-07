using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class UIBindingLine : MonoBehaviour
{
    public bool alt;
    [Space]
    public RectTransform lineRect;
    public float regularHeight = 48;
    public float altHeight = 116;
    public Color noneKeyBGColor = Color.cyan;
    [Space]
    public Text label;
    public BindingButton key1Button;
    public BindingButton key2Button;
    public BindingButton key3Button;
    public Button resetButton;
    public Button clearButton;
    public Button addAltButton;
    public UIBindingLine altLine;
    public Image bg;
    public RectTransform orText;

    private Binding bind;
    private Keys currentKeys;
    private int editingKey;

    private int pressFrame;
    
    private float setCooldownEndTime;
    private int setCooldownLastNum;
    private const float setCooldown = 0.5f;
    
    public static UnityAction onBindsRevert;
    public static UnityAction onBindsApply;
    public static UnityAction onBindsSync;
    public static UIBindingLine listeningLine;

    public bool IsListening => listeningLine == this;
    public bool IsAnyKeySet() => currentKeys.IsAnyKeySet();

    public void SetBinding(Binding binding, string name, bool isOdd)
    {
        bind = binding;
        currentKeys = alt ? bind.altKeys : bind.keys;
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
        onBindsRevert += RevertBinds;
        SettingsManager.onControlsLoaded.AddListener(UpdateButtons);

        if (alt) return;
        
        bg.CrossFadeAlpha(isOdd ? 0.5f : 1f, 0f, true);
        label.text = name;
        addAltButton.onClick.AddListener(AddAlt);
        altLine.SetBinding(binding, name, isOdd);
    }

    void KeyButtonPressed(int num)
    {
        if (Time.time <= setCooldownEndTime) return;
        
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
        currentKeys = alt ? bind.origAltKeys : bind.origKeys;
        //onBindsRevert += RevertBinds;
        StopEditingIfThis();
        UpdateButtons();
    }
    void ClearBind()
    {
        currentKeys.Clear();
        //onBindsRevert += RevertBinds;
        StopEditingIfThis();
        UpdateButtons();
    }
    void AddAlt()
    {
        altLine.gameObject.SetActive(true);
        altLine.KeyButtonPressed(1);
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
        currentKeys = alt ? bind.altKeys : bind.keys;
        //onBindsRevert -= RevertBinds;
        UpdateButtons();
    }
    void ApplyBinds()
    {
        if (alt)
            bind.altKeys = currentKeys;
        else
            bind.keys = currentKeys;
    }

    void SyncKeys()
    {
        currentKeys = alt ? bind.altKeys : bind.keys;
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
        //onBindsRevert += RevertBinds;
        UpdateButtons();
    }
    public void SetKey(int keyNum, KeyCode key)
    {
        setCooldownEndTime = Time.time + setCooldown;
        DisableKeyButtonForAFrame(keyNum);
        switch (keyNum)
        {
            case 1: currentKeys.key1 = key; break;
            case 2: currentKeys.key2 = key; break;
            case 3: currentKeys.key3 = key; break;
        }
        //onBindsRevert += RevertBinds;
        UpdateButtons();
    }
    public void SetKeyNoUpdate(int keyNum, KeyCode key)
    {
        setCooldownEndTime = Time.time + setCooldown;
        DisableKeyButtonForAFrame(keyNum);
        switch (keyNum)
        {
            case 1: currentKeys.key1 = key; break;
            case 2: currentKeys.key2 = key; break;
            case 3: currentKeys.key3 = key; break;
        }
        //onBindsRevert += RevertBinds;
    }
    public void DisableKeyButtonForAFrame(int keyNum)
    {
        switch (keyNum)
        {
            case 1: key1Button.DisableForAFrame(); break;
            case 2: key2Button.DisableForAFrame(); break;
            case 3: key3Button.DisableForAFrame(); break;
        }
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

        key1Button.image.color = currentKeys.key1 != KeyCode.None ? Color.white : noneKeyBGColor;
        key2Button.image.color = currentKeys.key2 != KeyCode.None ? Color.white : noneKeyBGColor;
        key3Button.image.color = currentKeys.key3 != KeyCode.None ? Color.white : noneKeyBGColor;

        if (listeningLine != this)
        {
            key1Button.dots.enabled = false;
            key2Button.dots.enabled = false;
            key3Button.dots.enabled = false;
            key1Button.label.text = currentKeys.key1.ToKeyName(true);
            key2Button.label.text = currentKeys.key2.ToKeyName(true);
            key3Button.label.text = currentKeys.key3.ToKeyName(true);
        }
        else
        {
            /*key1Button.label.text = editingKey == 1 ? listeningText : currentKeys.key1.ToKeyName(true);
            key2Button.label.text = editingKey == 2 ? listeningText : currentKeys.key2.ToKeyName(true);
            key3Button.label.text = editingKey == 3 ? listeningText : currentKeys.key3.ToKeyName(true);*/

            key1Button.dots.enabled = editingKey == 1;
            key2Button.dots.enabled = editingKey == 2;
            key3Button.dots.enabled = editingKey == 3;
            key1Button.label.text = currentKeys.key1.ToKeyName(true);
            key2Button.label.text = currentKeys.key2.ToKeyName(true);
            key3Button.label.text = currentKeys.key3.ToKeyName(true);
        }

        bool showResetBtn = currentKeys != (alt ? bind.origAltKeys : bind.origKeys);
        resetButton.gameObject.SetActive(showResetBtn);
        clearButton.gameObject.SetActive(!showResetBtn || alt);

        UpdateAltState();
    }
    void UpdateAltState()
    {
        if (alt)
        {
            altLine.UpdateAltState();
            return;
        }
        bool activeAlt = altLine.IsAnyKeySet() || altLine.IsListening;
        altLine.gameObject.SetActive(activeAlt);
        addAltButton.gameObject.SetActive(!activeAlt);
        lineRect.sizeDelta = new Vector2(lineRect.sizeDelta.x, activeAlt ? altHeight : regularHeight);
        altLine.SetOrTextPos();
    }

    private void SetOrTextPos()
    {
        BindingButton btn1 = altLine.key1Button;
        BindingButton btn2 = altLine.key2Button;
        BindingButton btn3 = altLine.key3Button;
        float x = btn1.rectTransform.anchoredPosition.x;
        float div = 1;
        if (btn2.gameObject.activeSelf)
        {
            x += btn2.rectTransform.anchoredPosition.x;
            div++;
        }
        if (btn3.gameObject.activeSelf)
        {
            x += btn3.rectTransform.anchoredPosition.x;
            div++;
        }
        x /= div;
        orText.anchoredPosition = new Vector2(x, orText.anchoredPosition.y);
    }

    void Update()
    {
        if (IsListening)
        {
            if (InputEx.AnyKeyDown)
            {
                KeyCode pressed = GetPressedButton();
                if (pressed != KeyCode.None)
                {
                    SetKeyNoUpdate(editingKey, pressed);
                    editingKey++;
                    if (editingKey > 3)
                    {
                        listeningLine = null;
                        setCooldownEndTime = Time.time + setCooldown;
                    }
                    UpdateButtons();
                }
            }
            var editingKeyCode = GetKey(editingKey - 1);
            if (Time.frameCount != pressFrame && editingKeyCode != KeyCode.None && InputEx.GetKeyUp(editingKeyCode))
            {
                listeningLine = null;
                setCooldownEndTime = Time.time + setCooldown;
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
            if (InputEx.GetKeyDown(key))
            {
                pressed = key;
                break;
            }
        }
        return pressed;
    }
}
