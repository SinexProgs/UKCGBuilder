using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class UKOpenAnimation : MonoBehaviour
{
    public bool useAnim = true;
    public float animSpeed = 8f;
    public float animStart = 0f;
    public bool ignoreStartScale = true;
    
    [SerializeField, HideInInspector] private Transform cachedTransform;
    private Vector2 startSize = Vector2.one;
    private Vector2 animStartSize = new Vector2(1f, startYSizeMult);
    //private bool initialized = false;
    
    void OnValidate()
    {
        cachedTransform = transform;
    }

    private const float startYSizeMult = 0.05f;

    void Initialize()
    {
        cachedTransform ??= transform;
        if (ignoreStartScale) return;
        startSize = cachedTransform.localScale;
        animStartSize.x = startSize.x;
        animStartSize.y = startSize.y * startYSizeMult;
        //initialized = true;
    }
    
    void Awake()
    {
        Initialize();
    }

    void OnEnable()
    {
        if (useAnim)
            StartCoroutine(OnEnableCoroutine());
        else
            cachedTransform.localScale = ignoreStartScale ? Vector3.one : startSize;
    }

    private const float phaseDelay = 0.1f;
    
    IEnumerator OnEnableCoroutine()
    {
        //if (!initialized) Initialize();
        float time = animStart;
        float timeDelayMult = 1f + phaseDelay;
        while (time <= 1f)
        {
            time += Time.deltaTime * animSpeed;
            Vector2 curScale = animStartSize;
            curScale.x *= Easing(Mathf.Clamp01(time*timeDelayMult));
            cachedTransform.localScale = curScale;
            yield return null;
        }
        while (time <= 2)
        {
            time += Time.deltaTime * animSpeed;
            Vector2 curScale = animStartSize;
            curScale.y = Mathf.LerpUnclamped(curScale.y, startSize.y, Easing(Mathf.Clamp01((time-1f)*timeDelayMult-phaseDelay)));
            cachedTransform.localScale = curScale;
            yield return null;
        }
        cachedTransform.localScale = startSize;
    }
    
    void OnDisable()
    {
        StopAllCoroutines();
    }

    float Easing(float t)
    {
        //return t * t * (3.0f - 2.0f * t);
        float sqt = t * t;
        return sqt / (2.0f * (sqt - t) + 1.0f);
    }
}
