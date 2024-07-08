using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DreamedBox : MonoBehaviour
{
    Renderer dreamedRenderer;
    Transform cameraTransform;

    void Start()
    {
        dreamedRenderer = GetComponent<Renderer>();
        cameraTransform = Camera.main.transform;
    }

    float nextTime;

    void Update()
    {
        if (nextTime < Time.time)
        {
            nextTime = Time.time + 3f;
            float posX = MathF.Abs(cameraTransform.position.x);
            float posY = MathF.Abs(cameraTransform.position.y);
            float posZ = MathF.Abs(cameraTransform.position.z);
            float maxPos = MathF.Max(MathF.Max(posX, posY), posZ);
            dreamedRenderer.enabled = maxPos > 900f;
        }
    }
}
