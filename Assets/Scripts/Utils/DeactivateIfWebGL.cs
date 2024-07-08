using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DeactivateIfWebGL : MonoBehaviour
{
    void Awake()
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
        gameObject.SetActive(false);
        #else
        gameObject.SetActive(true);
        #endif
        Destroy(this);
    }
}
