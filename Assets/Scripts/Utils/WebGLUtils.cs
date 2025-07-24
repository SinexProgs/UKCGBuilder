using System.Runtime.InteropServices;

#if UNITY_WEBGL && !UNITY_EDITOR
public static class WebGLUtils
{
    [DllImport("__Internal")]
    public static extern void DebugLog(string message);
}
#endif