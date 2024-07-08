using UnityEngine;
using UnityEngine.UI;

public class TextMonologWindow : MonoBehaviour
{
    public Text text;
    public UKOpenAnimation anim;
    [Space]
    public CanvasGroup blockGroup;

    public static TextMonologWindow instance;

    private int startFontSize = 23;
    
    void Awake()
    {
        instance = this;
        startFontSize = text.fontSize;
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

    public void DisplayTextInstant(string text) => DisplayTextInstant(text, startFontSize);
    public void DisplayTextInstant(string text, int fontSize)
    {
        anim.useAnim = false;
        gameObject.SetActive(true);
        this.text.text = text;
        this.text.fontSize = fontSize;
    }
    
    public void DisplayText(string text) => DisplayText(text, startFontSize);
    public void DisplayText(string text, int fontSize)
    {
        anim.useAnim = true;
        gameObject.SetActive(true);
        this.text.text = text;
        this.text.fontSize = fontSize;
    }

    public void HideText() => gameObject.SetActive(false);
}