using System;
using System.Collections.Generic;
using System.Globalization;
using DangerDungeon; 
using Skybull;      
using UnityEngine;

namespace Game
{
    public class AnalyticInitializer : MonoBehaviour
    {
        private float sessionStartTime;
        private bool isInitialized = false;

        private void Awake()
        {
            sessionStartTime = Time.realtimeSinceStartup;
            AnalyticService.SetParamsUpdater(OnUpdateDefaultParams);
            isInitialized = true;
        }

        private void OnUpdateDefaultParams(Dictionary<string, string> parameters)
        {
            int currentSessionSeconds = (int)(Time.realtimeSinceStartup - sessionStartTime);
            int totalPlayTime = PlayTime + currentSessionSeconds;
            if (SaveManager.Instance == null || SaveManager.Instance.save == null)
                return;
            string deviceTime = DateTime.UtcNow.ToString("G");
            parameters["install_dt"] = installDt;
            parameters["event_dt"] = deviceTime;
            parameters["country"] = RegionInfo.CurrentRegion.TwoLetterISORegionName; 
            parameters["platform"] = Application.platform.ToString();
            parameters["app_version"] = Application.version;
            parameters["min_app_version"] = minAppVersion;
            parameters["session_id"] = SaveManager.Instance.save.SessonId.ToString();
            parameters["playtime"] = totalPlayTime.ToString();
            parameters["device_model"] = SystemInfo.deviceModel;
            parameters["uuid"] = SystemInfo.deviceUniqueIdentifier;
        }
        #region PlayTime Logic
        public int PlayTime
        {
            get => PlayerPrefs.GetInt("play_time", 0);
            set => PlayerPrefs.SetInt("play_time", value);
        }

        private void OnApplicationPause(bool pause)
        {
            if (pause)
            {
                UpdateAndSavePlayTime();
            }
            else
            {
                sessionStartTime = Time.realtimeSinceStartup;
            }
        }

        private void OnApplicationQuit()
        {
            UpdateAndSavePlayTime();
        }

        private void UpdateAndSavePlayTime()
        {
            if (!isInitialized) return;

            int sessionTime = (int)(Time.realtimeSinceStartup - sessionStartTime);
            if (sessionTime > 0)
            {
                PlayTime += sessionTime;
                PlayerPrefs.Save();
            }
            sessionStartTime = Time.realtimeSinceStartup;
        }
        #endregion

        #region Getters/Setters cho Version và Install Date
        public string installDt
        {
            get
            {
                string storedDate = PlayerPrefs.GetString("install_dt");
                if (string.IsNullOrEmpty(storedDate))
                {
                    string now = DateTime.UtcNow.ToString("G");
                    PlayerPrefs.SetString("install_dt", now);
                    return now;
                }
                return storedDate;
            }
        }

        public string minAppVersion
        {
            get
            {
                string storedMinV = PlayerPrefs.GetString("minAppVersion");
                if (string.IsNullOrEmpty(storedMinV))
                {
                    PlayerPrefs.SetString("minAppVersion", Application.version);
                    return Application.version;
                }
                return storedMinV;
            }
        }
        #endregion
    }
}