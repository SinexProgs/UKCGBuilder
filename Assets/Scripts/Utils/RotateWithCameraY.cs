using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotateWithCameraY : MonoBehaviour
{
    private Transform _transform;

    void Awake() => _transform = transform;
    
    void Update() => _transform.rotation = Camera3DController.flatRotation;
}
