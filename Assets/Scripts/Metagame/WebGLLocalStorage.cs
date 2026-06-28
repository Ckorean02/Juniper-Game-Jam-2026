using System.Runtime.InteropServices;
using UnityEngine;

public static class WebGLLocalStorage
{
#if UNITY_WEBGL
    [DllImport("__Internal")]
    public static extern void MetaGameComplete(string key);
#endif
}
