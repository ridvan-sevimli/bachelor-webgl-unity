using System.Runtime.InteropServices;
using UnityEngine;

namespace WebCalls
{
    public class WebGLCalls : MonoBehaviour
    {
        #if UNITY_WEBGL && !UNITY_EDITOR
            [DllImport("__Internal")]
            private static extern void CallOnSuccess();

            [DllImport("__Internal")]
            private static extern void CallOnError(string msg);
        #else
            private static void CallOnSuccess() => Debug.Log("Simulated CallOnSuccess()");
            private static void CallOnError(string msg) => Debug.Log($"Simulated CallOnError({msg})");
        #endif

        public void TriggerSuccess()
        {
            CallOnSuccess();
        }

        public void TriggerError(string msg)
        {
            CallOnError(msg);
        }
    }
}