using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Solar
{
    public static class UpdateTimeExt
    {
        private static UpdateTimeManager _updateTimeManager;
        private static Coroutine _coroutineUpdate;
        private static WaitForSecondsRealtime _waitForTick = new WaitForSecondsRealtime(0.1f);
        private static List<IOnUpdateSecond> _onUpdateSeconds = new List<IOnUpdateSecond>();
        private static List<IOnUpdateTick> _onUpdateTick = new List<IOnUpdateTick>();
        private static int _counter = 0;
        private static float _timeScale = 1;

        public static void Init(UpdateTimeManager updateTimeManager)
        {
            _updateTimeManager = updateTimeManager;
            if (_coroutineUpdate == null)
                _coroutineUpdate = _updateTimeManager.StartCoroutine(OnUpdateTime());
        }
        private static IEnumerator OnUpdateTime()
        {
            while (true)
            {
                yield return _waitForTick;
                _counter++;
                OnUpdateTick();
                if (_counter >= 10)
                {
                    _counter = 0;
                    OnTriggerSecond();
                }
            }
        }

        internal static void PauseGame(bool pause)
        {
            if (pause)
                Time.timeScale = 0;
            else
                Time.timeScale = _timeScale;
        }

        internal static void SpeedUp(float speed)
        {
            if (speed < 0 || speed > 4)
            {
                return;
            }
            Time.timeScale = speed;
            _timeScale = speed;
        }

        private static void OnUpdateTick()
        {
            for (int i = _onUpdateTick.Count - 1; i >= 0; i--)
            {
                if (_onUpdateTick[i] != null)
                    _onUpdateTick[i].OnUpdateTick();
                else
                    _onUpdateTick.RemoveAt(i);
            }
        }

        public static void OnApplicationPause(bool pause)
        {
            if (_updateTimeManager == null)
                return;
            if (pause)
            {
                if (_coroutineUpdate != null)
                {
                    _updateTimeManager.StopCoroutine(_coroutineUpdate);
                    _coroutineUpdate = null;
                }
            }
            else
            {
                if (_coroutineUpdate == null)
                    _coroutineUpdate = _updateTimeManager.StartCoroutine(OnUpdateTime());
            }
        }
        private static void OnTriggerSecond()
        {
            for (int i = _onUpdateSeconds.Count - 1; i >= 0; i--)
            {
                if (_onUpdateSeconds[i] != null)
                    _onUpdateSeconds[i].OnUpdateSecond();
                else
                    _onUpdateSeconds.RemoveAt(i);
            }
        }
        public static void AddHandle<T>(T handle) where T : class
        {
            RemoveHandle(handle);
            if (handle is IOnUpdateSecond onUpdateSecond)
                _onUpdateSeconds.Add(onUpdateSecond);
            if (handle is IOnUpdateTick onUpdateTick)
                _onUpdateTick.Add(onUpdateTick);
        }
        public static void RemoveHandle<T>(T handle) where T : class
        {
            if (handle is IOnUpdateSecond onUpdateSecond)
                _onUpdateSeconds.Remove(onUpdateSecond);
            if (handle is IOnUpdateTick onUpdateTick)
                _onUpdateTick.Remove(onUpdateTick);
        }
    }
}
