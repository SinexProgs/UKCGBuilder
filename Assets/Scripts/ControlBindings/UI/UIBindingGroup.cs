using System;
using UnityEngine;

public class UIBindingGroup : MonoBehaviour
{
    public float animationSpeed = 2f;
    public CanvasGroup canvasGroup;

    public bool opened { get; private set; } = false;
    private float _openProgress = 0f;
    private RectTransform _rectTransform;

    private void Awake()
    {
        _rectTransform = (RectTransform)transform;
    }
    
    private void Update()
    {
        _openProgress = Mathf.Clamp01(_openProgress + Time.deltaTime * (opened ? animationSpeed : -animationSpeed));
        _rectTransform.localScale = new Vector3(1f, Ease(_openProgress), 1f);
        canvasGroup.interactable = _openProgress > 0.1f;
    }

    private static float Ease(float x)
    {
        float invX = 1 - x;
        return 1 - invX * invX;
    }

    public void Open() => opened = true;
    public void Close() => opened = false;
    public void Toggle() => opened ^= true;
}