using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using SFB;
using UnityEngine;
using UnityEngine.UI;

public class ScreenshotWindow : MonoBehaviour
{
    public RenderTexture screenshotRT;
    [Space]
    public GameObject curtain;
    public AspectRatioFitter previewAspectRatio;
    public RawImage previewImage;
    [Space]
    public InputFieldVector2IntGroup resolutionVecGroup;
    public Toggle transparentBGToggle;
    
    public Toggle cameraOrthoToggle;
    public Text cameraFOVSliderText;
    public SliderRound cameraFOVSlider;
    public InputFieldVector3Group cameraPosVecGroup;
    public InputFieldVector3Group cameraRotVecGroup;
    [Space]
    public Button snapButton;
    public Button cancelButton;

    public static ScreenshotWindow instance;

    
    void Start()
    {
        instance = this;

        /*var rtDescriptor = new RenderTextureDescriptor();
        var res = resolutionVecGroup.value;
        rtDescriptor.width = res.x;
        rtDescriptor.height = res.y;
        rtDescriptor.sRGB = true;
        rtDescriptor.colorFormat = RenderTextureFormat.Default;
        screenshotRT = new RenderTexture(rtDescriptor);
        screenshotRT.filterMode = FilterMode.Point;*/

        var camera = Camera3DController.instance;
        camera.cam.backgroundColor = Color.clear;
        
        resolutionVecGroup.onValueChanged.AddListener(UpdateRTSize);
        transparentBGToggle.onValueChanged.AddListener(UpdateBGState);

        cameraOrthoToggle.onValueChanged.AddListener(UpdateOrtho);
        cameraFOVSlider.onValueChanged.AddListener(UpdateFOV);
        cameraPosVecGroup.onValueChanged.AddListener(x => Camera3DController.instance.transform.position = x);
        cameraRotVecGroup.onValueChanged.AddListener(x => Camera3DController.instance.transform.eulerAngles = x);
        
        snapButton.onClick.AddListener(() =>
        {
            if (!performing) StartCoroutine(TakeScreenshot());
        });
        cancelButton.onClick.AddListener(Close);

        gameObject.SetActive(false);
    }

    void LateUpdate()
    {
        Camera3DController camera = Camera3DController.instance;
        Transform cameraTransform = camera.transform;
        if (cameraTransform.position != cameraPosVecGroup.value)
            cameraPosVecGroup.value = cameraTransform.position;
        if (cameraTransform.eulerAngles != cameraRotVecGroup.value)
            cameraRotVecGroup.value = cameraTransform.eulerAngles;
    }

    void UpdateAllSettings()
    {
        Camera3DController camera = Camera3DController.instance;
        UpdateRTSize(resolutionVecGroup.value);
        UpdateBGState(transparentBGToggle.isOn);
        UpdateOrtho(cameraOrthoToggle.isOn);
    }

    void UpdateRTSize(Vector2Int resolution)
    {
        screenshotRT.Release();
        screenshotRT.width = resolution.x;
        screenshotRT.height = resolution.y;
        screenshotRT.Create();
        float aspect = (float)resolution.x / resolution.y;
        previewAspectRatio.aspectRatio = aspect;
        Camera3DController.instance.cam.aspect = aspect;
    }

    void UpdateBGState(bool transparent)
    {
        Camera3DController.instance.cam.clearFlags = transparent ? CameraClearFlags.SolidColor : CameraClearFlags.Skybox;
    }

    void UpdateOrtho(bool ortho)
    {
        Camera3DController.instance.orthoView = ortho;
        if (ortho)
        {
            cameraFOVSliderText.text = "Size";
            cameraFOVSlider.precision = 4f;
            cameraFOVSlider.minValue = 1f;
            cameraFOVSlider.maxValue = 24f;
            cameraFOVSlider.value = SettingsManager.settings.orthoSize;
        }
        else
        {
            cameraFOVSliderText.text = "FOV";
            cameraFOVSlider.precision = 1f;
            cameraFOVSlider.minValue = 45f;
            cameraFOVSlider.maxValue = 120f;
            cameraFOVSlider.value = SettingsManager.settings.fov;
        }
    }

    void UpdateFOV(float fov)
    {
        var camera = Camera3DController.instance;
        if (camera.orthoView)
            camera.orthoSize = fov;
        else
            camera.fov = fov;
    }
    
    public void Open()
    {
        gameObject.SetActive(true);
        var camera = Camera3DController.instance;
        camera.updateViewParameters = false;
        camera.cam.targetTexture = screenshotRT;
        curtain.SetActive(true);
        UpdateAllSettings();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        var camera = Camera3DController.instance;
        camera.updateViewParameters = true;
        camera.cam.targetTexture = null;
        curtain.SetActive(false);
        camera.cam.clearFlags = CameraClearFlags.Skybox;
        camera.cam.ResetAspect();
    }

    bool performing = false;

    string GetFileName()
    {
        if (SessionManager.instance.patternHasSave)
            return $"{SessionManager.instance.lastFileName} screenshot";
        else
            return $"Screenshot";
    }
    
    #if UNITY_WEBGL && !UNITY_EDITOR
    [DllImport("__Internal")]
    private static extern void DownloadFile(string gameObjectName, string methodName, string filename, byte[] byteArray, int byteArraySize);
    IEnumerator TakeScreenshot()
    {
        performing = true;
        ScreenshotHandler handler = ScreenshotHandler.instance;
        handler.TakeScreenshot();
        while (handler.takeScreenshotOnNextFrame)
            yield return null;

        byte[] texBytes = handler.lastScreenshot.EncodeToPNG();
        DownloadFile(gameObject.name, nameof(OnScreenshotSaved), GetFileName() + ".png", texBytes, texBytes.Length);
    }
    public void OnScreenshotSaved()
    {
        performing = false;
        Close();
    }
    #else
    IEnumerator TakeScreenshot()
    {
        performing = true;
        ScreenshotHandler handler = ScreenshotHandler.instance;
        handler.TakeScreenshot();
        while (handler.takeScreenshotOnNextFrame)
            yield return null;

        byte[] texBytes = handler.lastScreenshot.EncodeToPNG();
        var path = StandaloneFileBrowser.SaveFilePanel("Save Screenshot", "", GetFileName(), "png");
        if (path.Length > 0)
        {
            File.WriteAllBytes(path, texBytes);
            performing = false;
            Close();
        }
        performing = false;
    }
    #endif
}
