using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Experimental.Rendering;

public class ScreenshotHandler : MonoBehaviour
{
    public static ScreenshotHandler instance;

    private Camera myCamera;
    public bool takeScreenshotOnNextFrame { get; private set; }
    public Texture2D lastScreenshot { get; private set; }

    private void Awake()
    {
        instance = this;
        myCamera = gameObject.GetComponent<Camera>();
    }
    
    private void OnPostRender()
    {
        if (takeScreenshotOnNextFrame) {
            RenderTexture renderTexture = myCamera.targetTexture;

            var lastRT = RenderTexture.active;
            RenderTexture.active = renderTexture;
            bool isLinear = !GraphicsFormatUtility.IsSRGBFormat(renderTexture.graphicsFormat);
            lastScreenshot = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA64, false, isLinear);
            Rect rect = new Rect(0, 0, renderTexture.width, renderTexture.height);
            lastScreenshot.ReadPixels(rect, 0, 0);
            lastScreenshot.Apply();
            RenderTexture.active = lastRT;
            
            takeScreenshotOnNextFrame = false;
        }
    }

    public void TakeScreenshot()
    {
        if (myCamera.targetTexture)
            takeScreenshotOnNextFrame = true;
    }
}
