using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SwitchIfWebGL : MonoBehaviour
{
    public GameObject normalGO;
    public GameObject webGLGO;

    void Awake()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        normalGO?.SetActive(false);
        webGLGO?.SetActive(true);
        #else
        normalGO?.SetActive(true);
        webGLGO?.SetActive(false);
        #endif
        Destroy(this);
    }
}
