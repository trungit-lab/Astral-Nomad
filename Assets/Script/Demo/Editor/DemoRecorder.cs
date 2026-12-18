using System;
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Input;
using UnityEditor.SceneManagement;
using UnityEngine;

// Records the level 1 demo video with Unity Recorder.
// Run: Unity.exe -projectPath <project> -executeMethod DemoRecorder.Record -astralDemo [-demoSeconds 75] [-demoOut <file without extension>]
// The editor opens, plays level 1 with DemoAutopilot, writes an MP4 and quits.
// The player's save file and tutorial progress are restored afterwards.
[InitializeOnLoad]
public static class DemoRecorder
{
    private const string KeyOut = "DemoRecorder.Out";
    private const string KeySeconds = "DemoRecorder.Seconds";
    private const string KeyTut = "DemoRecorder.TutorialStep";
    private const string KeySaveBackup = "DemoRecorder.SaveBackup";

    private static RecorderController _controller;
    private static bool _started;

    static DemoRecorder()
    {
        if (Array.IndexOf(Environment.GetCommandLineArgs(), DemoAutopilot.Arg) < 0)
            return;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    public static void Record()
    {
        string outPath = ArgValue("-demoOut") ?? Path.GetFullPath("Recordings/astral_demo");
        string seconds = ArgValue("-demoSeconds") ?? "75";
        SessionState.SetString(KeyOut, outPath);
        SessionState.SetString(KeySeconds, seconds);

        // Keep the player's own progress: tutorial step and save file.
        SessionState.SetInt(KeyTut, PlayerPrefs.GetInt(DemoAutopilot.TutorialStepKey, 0));
        string save = Path.Combine(Application.persistentDataPath, "data.json");
        if (File.Exists(save))
        {
            string backup = save + ".demo-backup";
            File.Copy(save, backup, true);
            SessionState.SetString(KeySaveBackup, backup);
        }

        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        EditorApplication.EnterPlaymode();
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (change == PlayModeStateChange.EnteredPlayMode)
            StartRecording();
        else if (change == PlayModeStateChange.EnteredEditMode && SessionState.GetString(KeyOut, "") != "")
            Finish();
    }

    private static void StartRecording()
    {
        float seconds = float.Parse(SessionState.GetString(KeySeconds, "75"), System.Globalization.CultureInfo.InvariantCulture);
        var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
        var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
        movie.name = "Astral Nomad demo";
        movie.Enabled = true;
        movie.OutputFormat = MovieRecorderSettings.VideoRecorderOutputFormat.MP4;
        movie.VideoBitRateMode = VideoBitrateMode.High;
        movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = 720, OutputHeight = 1280 };
        movie.AudioInputSettings.PreserveAudio = true;
        movie.OutputFile = SessionState.GetString(KeyOut, "Recordings/astral_demo");

        settings.AddRecorderSettings(movie);
        settings.SetRecordModeToTimeInterval(0f, seconds);
        settings.FrameRate = 30f;
        settings.FrameRatePlayback = FrameRatePlayback.Constant;
        settings.CapFrameRate = true;

        _controller = new RecorderController(settings);
        _controller.PrepareRecording();
        _started = _controller.StartRecording();
        Debug.Log($"[DemoRecorder] recording started={_started}, {seconds}s -> {movie.OutputFile}.mp4");
        EditorApplication.update += WatchRecording;
    }

    private static void WatchRecording()
    {
        if (!_started || _controller == null || _controller.IsRecording())
            return;
        EditorApplication.update -= WatchRecording;
        Debug.Log("[DemoRecorder] recording finished");
        EditorApplication.ExitPlaymode();
    }

    private static void Finish()
    {
        PlayerPrefs.SetInt(DemoAutopilot.TutorialStepKey, SessionState.GetInt(KeyTut, 0));
        PlayerPrefs.Save();
        string backup = SessionState.GetString(KeySaveBackup, "");
        if (backup != "" && File.Exists(backup))
        {
            File.Copy(backup, backup.Replace(".demo-backup", ""), true);
            File.Delete(backup);
        }
        SessionState.EraseString(KeyOut);
        Debug.Log("[DemoRecorder] restored save and tutorial progress, quitting");
        EditorApplication.Exit(0);
    }

    private static string ArgValue(string name)
    {
        var args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
