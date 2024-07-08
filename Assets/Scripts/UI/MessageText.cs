using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MessageText : MonoBehaviour
{
    public Text messageText;
    public CanvasRenderer messageFade;
    public CanvasGroup messageGroup;
    public Button messageButton;

    private static MessageText instance;
    
    void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
    }

    public static void DisplayMessage(string message, Color color, float duration = 5f)
    {
        instance.messageText.color = color;
        instance.gameObject.SetActive(true);
        instance.StopAllCoroutines();
        instance.messageButton.interactable = false;
        instance.StartCoroutine(instance.DisplayMessageRoutine(message, duration));
    }
    public static void DisplayMessage(string message, float duration = 5f)
    {
        instance.messageText.color = Color.white;
        instance.gameObject.SetActive(true);
        instance.StopAllCoroutines();
        instance.messageButton.interactable = false;
        instance.StartCoroutine(instance.DisplayMessageRoutine(message, duration));
    }
    public static void DisplayMessage(string message, UnityAction pressAction, Color color, float duration = 5f)
    {
        instance.messageText.color = color;
        instance.gameObject.SetActive(true);
        instance.StopAllCoroutines();
        instance.messageButton.onClick.AddListener(pressAction);
        instance.messageButton.interactable = true;
        instance.StartCoroutine(instance.DisplayMessageRoutine(message, duration));
    }
    public static void DisplayMessage(string message, UnityAction pressAction, float duration = 5f)
    {
        instance.messageText.color = Color.white;
        instance.gameObject.SetActive(true);
        instance.StopAllCoroutines();
        instance.messageButton.onClick.AddListener(pressAction);
        instance.messageButton.interactable = true;
        instance.StartCoroutine(instance.DisplayMessageRoutine(message, duration));
    }

    private IEnumerator DisplayMessageRoutine(string message, float duration)
    {
        messageText.text = message;
        messageGroup.alpha = 1f;
        float fadeTime = 1f;
        messageFade.SetAlpha(1f);
        while (fadeTime > 0f)
        {
            fadeTime -= Time.deltaTime;
            messageFade.SetAlpha(fadeTime);
            yield return null;
        }
        yield return new WaitForSeconds(duration - 1f);
        float fadeOutTime = 1f;
        while (fadeOutTime > 0f)
        {
            fadeOutTime -= Time.deltaTime;
            messageGroup.alpha = fadeOutTime;
            yield return null;
        }
        messageButton.onClick.RemoveAllListeners();
        gameObject.SetActive(false);
    }
}
