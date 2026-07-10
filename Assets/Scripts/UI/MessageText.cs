using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Text messageText;
    public CanvasRenderer messageFade;
    public CanvasGroup messageGroup;
    public Button messageButton;
    [Space]
    public float flashFadeDuration = 1f;
    public float fadeOutDuration = 3f;
    public float fadeOutInterruptDuration = 0.5f;
    [Space]
    public bool showErrors = true;
    public float errorsCooldown = 0.5f;

    private static MessageText instance;
    private static (string condition, string stackTrace, LogType type) lastShownError;
    private static UnityAction copyErrorAction = CopyLastError;
    
    private bool isHoveredOver = false;
    private float errorCooldownEndTime;
    
    void Awake()
    {
        instance = this;
        gameObject.SetActive(false);
        if (showErrors)
            Application.logMessageReceived += LogError;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.F7)) 
            CopyLastError();
    }

    private void LogError(string condition, string stackTrace, LogType type)
    {
        if (errorCooldownEndTime > Time.time || !showErrors) return;
        errorCooldownEndTime = Time.time + errorsCooldown;
        if (type is LogType.Error or LogType.Exception or LogType.Assert)
        {
            lastShownError = (condition, stackTrace, type);
            DisplayMessage($"<i>ERROR! CLICK OR PRESS F7 TO COPY AND REPORT!</i>\n{condition}", copyErrorAction, Color.red, 10f);
        }
    }

    private static void CopyLastError()
    {
        string text =
            new StringBuilder().Append(lastShownError.type.ToString())
                .Append(", ")
                .Append(Application.platform.ToString())
                .Append(", v")
                .Append(Application.version)
                .AppendLine(":")
                .AppendLine(lastShownError.condition)
                .AppendLine("\nSTACK TRACE:")
                .Append(lastShownError.stackTrace)
                .ToString();
        GUIUtility.systemCopyBuffer = text;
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
            fadeTime -= Time.deltaTime / flashFadeDuration;
            messageFade.SetAlpha(fadeTime);
            yield return null;
        }
        float durationWaitTime = duration;
        while (durationWaitTime > 0f)
        {
            if (!isHoveredOver)
                durationWaitTime -= Time.deltaTime;
            yield return null;
        }
        float fadeOutTime = 1f;
        while (fadeOutTime > 0f)
        {
            if (isHoveredOver)
                fadeOutTime = Mathf.Min(fadeOutTime + Time.deltaTime / fadeOutInterruptDuration, 1f);
            else
                fadeOutTime -= Time.deltaTime / fadeOutDuration;
            messageGroup.alpha = fadeOutTime;
            yield return null;
        }
        messageButton.onClick.RemoveAllListeners();
        gameObject.SetActive(false);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        isHoveredOver = true;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isHoveredOver = false;
    }
}
