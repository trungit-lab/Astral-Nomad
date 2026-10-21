using System.Diagnostics;
using System.Threading.Tasks;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace NQTrung
{
    /// <summary>
    /// Logger. Log on Editor or In Development build
    /// </summary>
    public static class Logs
    {
        [Conditional("DEVELOPMENT_BUILD"), Conditional("UNITY_EDITOR")]
        public static void Error(string msg)
        {
            Debug.LogError(msg);
        }

        [Conditional("DEVELOPMENT_BUILD"), Conditional("UNITY_EDITOR")]
        public static void Warning(string msg, bool onDevice = false)
        {
            Debug.LogWarning(msg);
        }

        [Conditional("DEVELOPMENT_BUILD"), Conditional("UNITY_EDITOR")]
        public static void Info(string msg, bool onDevice = false)
        {
            Debug.Log(msg);
        }
        
        [Conditional("UNITY_EDITOR")]
        public static async void PauseEditor(float delaySecond = 0)
        {
            if (delaySecond > 0)
                await Task.Delay(Mathf.FloorToInt(delaySecond * 1000));

            Debug.Break();
        }
    }
}