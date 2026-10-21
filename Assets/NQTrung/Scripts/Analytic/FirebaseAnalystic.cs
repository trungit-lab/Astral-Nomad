using System.Collections.Generic;
using Firebase.Extensions;
using NQTrung;
using UnityEngine;
using UnityEngine.Analytics;

namespace DangerDungeon
{
    public class FirebaseAnalystic : MonoBehaviour, IAnalyticSender
    {
        private bool _checkDependencyDone = false;

        public bool CheckDependencyDone { get => _checkDependencyDone; }

        private void Awake()
        {
            // Temporarily disabled: do not register or initialize remote analytics.
            // AnalyticService.AddSender(this);
            _checkDependencyDone = true; // Dependency check skipped while analytics is disabled.
            // _checkDependencyDone = false;
            // //_firebaseCrashlyticsFrame = new FirebaseCrashlyticsFrame();
            // //Debug.Log(_firebaseCrashlyticsFrame.lineNumber);
            // Firebase.FirebaseApp.CheckAndFixDependenciesAsync().ContinueWithOnMainThread(task =>
            // {
            //     _checkDependencyDone = true;
            //     var dependencyStatus = task.Result;
            //     if (dependencyStatus == Firebase.DependencyStatus.Available)
            //     {
            //         // Create and hold a reference to your FirebaseApp,
            //         // where app is a Firebase.FirebaseApp property of your application class.
            //         // app = Firebase.FirebaseApp.DefaultInstance;
// 
            //         // Set a flag here to indicate whether Firebase is ready to use by your app.
            //         Debug.Log("Firebase dependencies are available.");
            //     }
            //     else
            //     {
            //         UnityEngine.Debug.LogError(System.String.Format(
            //           "Could not resolve all Firebase dependencies: {0}", dependencyStatus));
            //         // Firebase Unity SDK is not safe to use here.
            //     }
            // });
        }
        public void sendEvent(string eventName, Dictionary<string, string> eventValues)
        {
            List<Firebase.Analytics.Parameter> parameters = new List<Firebase.Analytics.Parameter>();
            foreach (var evtValue in eventValues)
            {
                parameters.Add(new Firebase.Analytics.Parameter(evtValue.Key, evtValue.Value));
            }
            // Temporarily disabled: keep this API callable without sending events.
            // Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName, parameters.ToArray());
        }

        public void sendEvent(string eventName, Dictionary<string, string> eventValues, Dictionary<string, double> eventValuesDouble)
        {
            List<Firebase.Analytics.Parameter> parameters = new List<Firebase.Analytics.Parameter>();
            foreach (var evtValue in eventValues)
            {
                parameters.Add(new Firebase.Analytics.Parameter(evtValue.Key, evtValue.Value));
            }
            foreach (var evtValue in eventValuesDouble)
            {
                parameters.Add(new Firebase.Analytics.Parameter(evtValue.Key, evtValue.Value));
            }
            // Temporarily disabled: keep this API callable without sending events.
            // Firebase.Analytics.FirebaseAnalytics.LogEvent(eventName, parameters.ToArray());
        }

        public void OnSendEvent(string evtName, Dictionary<string, string> evtParams)
        {
            sendEvent(eventName: evtName, eventValues: evtParams);
        }
    }
}
