using System;
using System.IO;
using System.Text;
using UnityEngine;
using Object = UnityEngine.Object;

namespace NQTrung
{
    /// <summary>
    /// Demo mode for live presentations.
    ///
    /// While demo mode is on, every Error / Assert / Exception raised through Unity's logger
    /// (Debug.LogError, Debug.LogException, and unhandled exceptions in MonoBehaviour callbacks)
    /// is written to persistentDataPath/demo_errors.log instead of the Console, so the Console
    /// stays clean and "Error Pause" is never triggered. Info and warnings go to the Console as usual.
    ///
    /// Nothing is thrown away: check demo_errors.log after each run.
    /// In the Editor the toggle is Tools > A01 > Demo Mode (on by default). In player builds it is always on.
    /// Errors raised by the engine itself (not through the managed logger) still reach the Console;
    /// they are also copied to the file.
    /// </summary>
    public static class DemoErrorGuard
    {
        public const string EditorPrefKey = "A01_DemoMode";

        static readonly object gate = new object();
        static StreamWriter writer;
        static ILogHandler originalHandler;

        public static string LogPath { get; private set; }
        public static int CapturedCount { get; private set; }

        public static bool DemoModeEnabled
        {
            get
            {
#if UNITY_EDITOR
                return UnityEditor.EditorPrefs.GetBool(EditorPrefKey, true);
#else
                return true;
#endif
            }
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Init()
        {
            Close(); // in case domain reload is disabled and a previous play session left it installed

            LogPath = Path.Combine(Application.persistentDataPath, "demo_errors.log");
            CapturedCount = 0;
            try
            {
                writer = new StreamWriter(LogPath, true, Encoding.UTF8) { AutoFlush = true };
                writer.WriteLine($"==== session start {DateTime.Now:yyyy-MM-dd HH:mm:ss} (v{Application.version}, demo mode {(DemoModeEnabled ? "on" : "off")}) ====");
            }
            catch (Exception e)
            {
                writer = null;
                Debug.LogWarning("DemoErrorGuard: cannot open log file: " + e.Message);
            }

            if (DemoModeEnabled)
            {
                originalHandler = Debug.unityLogger.logHandler;
                Debug.unityLogger.logHandler = new FileRoutingLogHandler(originalHandler);
            }

            // Errors that still reach the Console (engine errors, or everything when demo mode is off).
            Application.logMessageReceivedThreaded += OnConsoleMessage;
            AppDomain.CurrentDomain.UnhandledException += OnUnhandled;
            Application.quitting += Close;
        }

        static void OnConsoleMessage(string condition, string stackTrace, LogType type)
        {
            if (type == LogType.Log || type == LogType.Warning) return;
            Write($"[{type}] {condition}\n{stackTrace}");
        }

        static void OnUnhandled(object sender, UnhandledExceptionEventArgs args)
        {
            Write($"[UnhandledException] {args.ExceptionObject}");
        }

        static void Write(string text)
        {
            lock (gate)
            {
                CapturedCount++;
                if (writer == null) return;
                try
                {
                    writer.WriteLine($"{DateTime.Now:HH:mm:ss.fff} {text}");
                }
                catch
                {
                    // Logging must never be the thing that breaks the game.
                }
            }
        }

        static void Close()
        {
            Application.logMessageReceivedThreaded -= OnConsoleMessage;
            AppDomain.CurrentDomain.UnhandledException -= OnUnhandled;
            Application.quitting -= Close;

            // Restore the normal logger so Editor errors outside Play mode show as usual.
            if (Debug.unityLogger.logHandler is FileRoutingLogHandler routing)
                Debug.unityLogger.logHandler = routing.Inner;
            originalHandler = null;

            lock (gate)
            {
                try
                {
                    if (writer != null)
                    {
                        writer.WriteLine($"==== session end {DateTime.Now:HH:mm:ss}, {CapturedCount} error(s) captured ====");
                        writer.Dispose();
                    }
                }
                catch { }
                writer = null;
            }
        }

        sealed class FileRoutingLogHandler : ILogHandler
        {
            public ILogHandler Inner { get; }

            public FileRoutingLogHandler(ILogHandler inner) { Inner = inner; }

            public void LogFormat(LogType logType, Object context, string format, params object[] args)
            {
                if (logType == LogType.Log || logType == LogType.Warning)
                {
                    Inner.LogFormat(logType, context, format, args);
                    return;
                }

                string message;
                try { message = args == null || args.Length == 0 ? format : string.Format(format, args); }
                catch { message = format; }

                Write($"[{logType}] {message}{Where(context)}\n{new System.Diagnostics.StackTrace(1, true)}");
            }

            public void LogException(Exception exception, Object context)
            {
                Write($"[Exception] {exception}{Where(context)}");
            }

            static string Where(Object context)
            {
                // context.name is a Unity API call and throws off the main thread.
                try { return context != null ? $" (context: {context.name})" : ""; }
                catch { return ""; }
            }
        }
    }
}
