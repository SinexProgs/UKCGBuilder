using System;
using SinexProgs.Helpers;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class Camera3DController : MonoBehaviour
{
    public bool allowControl = true;
    public bool autoRecieveSettings = true;
    public bool updateViewParameters = true;
    [Space]
    public float movementSpeed = 3f;
    public float movementSprintSpeed = 4.5f;
    public float sensetivity = 2f;
    [Space]
    public float fov = 90;
    public bool orthoView = false;
    public float orthoSize = 8f;
    public PrefabFilterFlag prefabFilter;
    public bool showHeightNum = false;
    public Transform axisObject;
    [Space]
    public bool fullCaptureMode = true;
    //public bool allowCameraClipping = false;
    //public float cameraHitboxRadius = 0.25f;

    public static Camera3DController instance;
    public static Quaternion flatRotation { get; private set; }

    public Camera cam { get; private set; }

    private TransformData perspDefaultTransformData = new TransformData(new Vector3(-2, 10, -2), Quaternion.Euler(45, 45, 0));
    private TransformData orthoDefaultTransformData = new TransformData(new Vector3(-20, 22.45f, -20), Quaternion.Euler(30, 45, 0));

    //private TransformData perspTransformData = new TransformData(new Vector3(-2, 10, -2), Quaternion.Euler(45, 45, 0));
    //private TransformData orthoTransformData = new TransformData(new Vector3(-20, 21, -20), Quaternion.Euler(30, 45, 0));

    private Vector3 orthoOrigin = new Vector3(7.5f,0,7.5f);
    private float lastOriginChangeTime = 0;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        cam = GetComponent<Camera>();
        orthoView = SettingsManager.values.orthoView;
        SyncTransform(false);
    }

    bool canControl => allowControl && ViewportUI.instance.focused;

    bool moveOrtho = false;
    public void ToggleMoveOrtho() => moveOrtho.Invert();
    public void ResetOrthoCenter()
    {
        orthoOrigin = new Vector3(7.5f, 0, 7.5f);
        axisObject.position = orthoOrigin;
    }
    public bool CanMoveOrtho() => orthoView;

    bool prevFullCap = false;
    float prevFov = -1;
    bool prevOrtho = false;
    float prevOrthoSize = -1;
    PrefabFilterFlag prevPrefabFilter = PrefabFilterFlag.All;
    bool prevShowHeightNum = true;

    public void ResetCurrentView()
    {
        EditorValuesContainer values = SettingsManager.values;
        if (orthoView)
        {
            values.orthoTransData = orthoDefaultTransformData;
            orthoOrigin = new Vector3(7.5f, 0, 7.5f);
            axisObject.position = orthoOrigin;
        }
        else
            values.perspTransData = perspDefaultTransformData;
        SyncTransform(false);
        ChangeHighlighter.Trigger("ResetView");
    }

    public void ToggleOrtho()
    {
        SettingsManager.values.orthoView.Invert();
        ChangeHighlighter.Trigger("ToggleOrtho");
    }

    public void SyncTransform(bool changed = true)
    {
        EditorValuesContainer values = SettingsManager.values;
        if (orthoView)
        {
            if (changed)
                values.perspTransData = new TransformData(transform);
            values.orthoTransData.ApplyOnTransform(transform);
        }
        else
        {
            if (changed)
                values.orthoTransData = new TransformData(transform);
            values.perspTransData.ApplyOnTransform(transform);
        }
    }

    void Update()
    {
        Transform trans = transform;

        if (autoRecieveSettings)
        {
            EditorValuesContainer values = SettingsManager.values;
            SettingsContainer settings = SettingsManager.settings;
            this.movementSpeed = settings.cameraSpeed;
            movementSprintSpeed = settings.cameraSprintSpeed;
            sensetivity = settings.cameraSensetivity;
            if (updateViewParameters)
            {
                fov = settings.fov;
                orthoView = values.orthoView;
                orthoSize = settings.orthoSize;
            }
            prefabFilter = values.prefabFilterFlag;
            showHeightNum = values.showHeightNum;
        }

        if (!canControl)
        {
            fullCaptureMode = false;
        }
        if (prevFullCap != fullCaptureMode)
        {
            prevFullCap = fullCaptureMode;
            Cursor.lockState = fullCaptureMode ? CursorLockMode.Locked : CursorLockMode.None;
            ChangeHighlighter.Trigger("FullCapture");
        }
        if (prevFov != fov)
        {
            prevFov = fov;
            cam.fieldOfView = fov;
        }
        if (prevOrtho != orthoView)
        {
            prevOrtho = orthoView;
            cam.orthographic = orthoView;
            SyncTransform();
        }
        if (prevOrthoSize != orthoSize)
        {
            prevOrthoSize = orthoSize;
            cam.orthographicSize = orthoSize;
        }
        if (prevPrefabFilter != prefabFilter || prevShowHeightNum != showHeightNum)
        {
            prevPrefabFilter = prefabFilter;
            prevShowHeightNum = showHeightNum;
            int mask = cam.cullingMask;
            UsefulFunctions.SetBitRef(ref mask, showHeightNum, 3);
            UsefulFunctions.SetBitRef(ref mask, (prefabFilter & PrefabFilterFlag.Stairs)     == PrefabFilterFlag.Stairs,      7);
            UsefulFunctions.SetBitRef(ref mask, (prefabFilter & PrefabFilterFlag.JumpPad)    == PrefabFilterFlag.JumpPad,     8);
            UsefulFunctions.SetBitRef(ref mask, (prefabFilter & PrefabFilterFlag.Melee)      == PrefabFilterFlag.Melee,       9);
            UsefulFunctions.SetBitRef(ref mask, (prefabFilter & PrefabFilterFlag.Projectile) == PrefabFilterFlag.Projectile, 10);
            UsefulFunctions.SetBitRef(ref mask, (prefabFilter & PrefabFilterFlag.Hideous)    == PrefabFilterFlag.Hideous,    11);
            cam.cullingMask = mask;
        }

        if (!allowControl) return;
        Vector3 movement = AdvancedHotkeys.CameraMovement;
        float movementSpeed = this.movementSpeed;
        if (Hotkeys.Sprinting.IsHeld()) movementSpeed = movementSprintSpeed;
        Vector3 finalMovement = Vector3.zero;
        if (orthoView)
        {
            bool moveCenter = Hotkeys.MoveOrthoOrigin.IsHeld() || moveOrtho;
            axisObject.gameObject.SetActive(moveCenter);
            if (moveCenter)
            {
                if (Time.time > lastOriginChangeTime)
                {
                    if (movement.sqrMagnitude > 0f)
                    {
                        float angle = Mathf.Round(trans.rotation.eulerAngles.y / 90f) * 90f;
                        Vector3 change = Quaternion.Euler(0f, angle, 0f) * movement;
                        orthoOrigin += change * 0.5f;
                        orthoOrigin.x = Mathf.Clamp(orthoOrigin.x, -16, 32);
                        orthoOrigin.y = Mathf.Clamp(orthoOrigin.y, -16, 32);
                        orthoOrigin.z = Mathf.Clamp(orthoOrigin.z, -16, 32);
                        axisObject.position = orthoOrigin;
                        lastOriginChangeTime = Time.time + 0.25f;
                    }
                }
            }
            else
            {
                float orthoSize = SettingsManager.settings.orthoSize + movement.y * movementSpeed * Time.deltaTime;
                orthoSize = Mathf.Clamp(orthoSize, 1f, 24f);
                SettingsManager.settings.orthoSize = orthoSize;
                //float moveZ = movement.z;
                movement.y = movement.z;
                movement.z = 0;
                finalMovement = transform.TransformDirection(movement);
                //finalMovement.y = moveZ;
                finalMovement *= movementSpeed;
            }
        }
        else
        {
            finalMovement = transform.TransformDirection(movement) * movementSpeed;
        }
        if (Hotkeys.ToggleOrtho.IsDown()) ToggleOrtho();
        if (Hotkeys.ResetCurrentView.IsDown()) ResetCurrentView();
        /*if (!allowCameraClipping)
        {
            if (Physics.CheckSphere(transform.position + (finalMovement * Time.deltaTime), cameraHitboxRadius))
            {
                if (Physics.Raycast(transform.position, finalMovement, out RaycastHit hit)) 
                {
                    float okDistance = hit.distance - cameraHitboxRadius;
                    if (okDistance < 0)
                    finalMovement = -Vector3.ClampMagnitude(finalMovement, -okDistance * Time.deltaTime);
                    else
                    finalMovement = Vector3.ClampMagnitude(finalMovement, okDistance * Time.deltaTime);
                    if (hit.normal.x != 0) finalMovement.x = 0;
                    if (hit.normal.y != 0) finalMovement.y = 0;
                    if (hit.normal.z != 0) finalMovement.z = 0;
                }
            }
        }*/
        trans.Translate(finalMovement * Time.deltaTime, Space.World);

        if (fullCaptureMode || Hotkeys.DragRotateCamera.IsHeld())
        {
            float xDel = Input.GetAxisRaw("Mouse X") * sensetivity;
            float yDel = -Input.GetAxisRaw("Mouse Y") * sensetivity;
            Quaternion horiz = Quaternion.AngleAxis(xDel, Vector3.up);
            Quaternion vert = Quaternion.AngleAxis(yDel, Vector3.right);

            Quaternion prevRot = trans.rotation;
            Quaternion newRot = horiz * prevRot * vert;
            trans.rotation = newRot;
            if (orthoView)
            {
                Quaternion diffRot = newRot * Quaternion.Inverse(prevRot);
                trans.position = RotateAroundPoint(trans.position, orthoOrigin, diffRot);
            }
            //float angle = transform.eulerAngles.y;
            //Vector3 yRotAxis = AngleToVector(Mathf.Repeat(angle+90, 360f));
            //transform.RotateAround(orthoOrigin, Vector3.up, xDel);
            //transform.RotateAround(orthoOrigin, yRotAxis, yDel);

            Vector3 RotateAroundPoint(Vector3 point, Vector3 pivot, Quaternion angle) {
                return angle * (point - pivot) + pivot;
            }
        }

        flatRotation = Quaternion.Euler(90f, trans.rotation.eulerAngles.y, 0f);
    }
}

[Serializable]
public struct TransformData
{
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;

    public bool local;

    public TransformData(Vector3 pos, Quaternion rot, Vector3 scale, bool local = true)
    {
        position = pos;
        rotation = rot;
        this.scale = scale;
        this.local = local;
    }

    public TransformData(Vector3 pos, Quaternion rot, bool local = true)
    {
        position = pos;
        rotation = rot;
        scale = Vector3.one;
        this.local = local;
    }

    public TransformData(Transform transform, bool local = true)
    {
        this.local = local;

        if (local)
        {
            this.position = transform.localPosition;
            this.rotation = transform.localRotation;
            this.scale = transform.localScale;
        }
        else
        {
            this.position = transform.position;
            this.rotation = transform.rotation;
            this.scale = transform.lossyScale;
        }

    }

    public void ApplyOnTransform(Transform transform)
    {
        if (local)
        {
            transform.localPosition = position;
            transform.localRotation = rotation;
            transform.localScale = scale;
        }
        else
        {
            transform.position = position;
            transform.rotation = rotation;
            transform.localScale = new Vector3(scale.x / transform.lossyScale.x, scale.y / transform.lossyScale.y, scale.z / transform.lossyScale.z); ;
        }
    }
}
