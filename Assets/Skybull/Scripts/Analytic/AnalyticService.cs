using System;
using System.Collections.Generic;
using Game;

namespace Skybull
{
    public interface IAnalyticSender
    {
        void OnSendEvent(string evtName, Dictionary<string, string> evtParams);
    }
    
    public static class AnalyticService
    {
        private static readonly List<IAnalyticSender> _analyticSenders = new List<IAnalyticSender>();
        
        private static Dictionary<string, string> _analyticParams = new Dictionary<string, string>();

        private static Action<Dictionary<string, string>> _defaultParameterUpdater = null;

        /// <summary>
        /// Add an analytic sender
        /// </summary>
        /// <param name="analyticSender"></param>
        public static void AddSender(IAnalyticSender analyticSender)
        {
            _analyticSenders.Remove(analyticSender);
            _analyticSenders.Add(analyticSender);
        }

        /// <summary>
        /// Set parameter updater
        /// </summary>
        /// <param name="defaultParamsUpdater"></param>
        public static void SetParamsUpdater(Action<Dictionary<string, string>> defaultParamsUpdater)
        {
            _defaultParameterUpdater = defaultParamsUpdater;
        }

        /// <summary>
        /// Get default Parameter
        /// </summary>
        /// <returns></returns>
        public static Dictionary<string, string> GetDefaultParams()
        {
            _analyticParams.Clear();
            _defaultParameterUpdater?.Invoke( _analyticParams);
            return _analyticParams;
        }
        
        public static void SendEventButtonClick( string source, string subSource)
        {
            var evtParams = GetDefaultParams();
            evtParams.Add("source", source);
            evtParams.Add("sub_source", subSource);
            SendEvent("button_click", evtParams);
        }

        public static void SendEventRoomFinish(string dungeonName, string roomName)
        {
            var evtParams = GetDefaultParams();
            evtParams.Add("dungeon_name", dungeonName);
            evtParams.Add("room_name", roomName);
            SendEvent("event_room_finish", evtParams);
        }

        public static void SendEventDugeonLose(string dungeonName, string roomName)
        {
            var evtParams = GetDefaultParams();
            evtParams.Add("dungeon_name", dungeonName);
            evtParams.Add("room_name", roomName);
            SendEvent("event_dungeon_lose", evtParams);
        }

        public static void SendEventDugeonWin(string dungeonName, string roomName)
        {
            var evtParams = GetDefaultParams();
            evtParams.Add("dungeon_name", dungeonName);
            evtParams.Add("room_name", roomName);
            SendEvent("event_dungeon_win", evtParams);
        }
        public static void SendEventDugeonStart(string dungeonName)
        {
            var evtParams = GetDefaultParams();
            evtParams.Add("dungeon_name", dungeonName);
            SendEvent("event_dungeon_start", evtParams);
        }


        /// <summary>
        /// Send Analytic Event
        /// </summary>
        /// <param name="evtName"></param>
        /// <param name="evtParams"></param>
        private static void SendEvent(string evtName, Dictionary<string, string> evtParams)
        {
            Logs.Info($"[AnalyticService] SendEvent: {evtName}| Params: {evtParams.GetFormatParams()}");
            foreach (var sender in _analyticSenders)
            {
                sender.OnSendEvent(evtName, evtParams); 
            }
        }

        private static string GetFormatParams(this Dictionary<string, string> evtParams)
        {
            string formatParams = string.Empty;

            if (evtParams != null)
                foreach (var kvp in evtParams)
                    formatParams += $"{kvp.Key}={kvp.Value}|";

            return formatParams;
        }
    }
}