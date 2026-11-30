using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class IngameRedrawPreview
{
    const string Key = "IngameRedrawPreview.Active";
    static double started;
    static bool launched;
    static int firstFrame;
    static IngameRedrawPreview()
    {
        if (SessionState.GetBool(Key, false)) EditorApplication.update += Tick;
        if (File.Exists("Reports/IngameRedraw/preview-request.txt"))
            EditorApplication.delayCall += () => { File.Delete("Reports/IngameRedraw/preview-request.txt"); Start(); };
    }
    [MenuItem("Tools/Ingame Art/Preview Redrawn Sprites")]
    public static void Start()
    {
        if (Application.productName != "CB-A01-20261010") throw new Exception("Wrong project");
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        if (!EditorApplication.isPlaying && UnityEngine.SceneManagement.SceneManager.GetActiveScene().path != "Assets/Scenes/Main.unity")
        {
            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().isDirty) throw new Exception("Save scene before preview");
            EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        }
        NativeOracleGameView.SetSize();
        SessionState.SetBool(Key, true);
        EditorApplication.update -= Tick;
        EditorApplication.update += Tick;
        if (!EditorApplication.isPlaying) EditorApplication.EnterPlaymode();
    }
    static void Tick()
    {
        if (!EditorApplication.isPlaying || EditorApplication.isCompiling) { started = 0; return; }
        if (started == 0) { started = EditorApplication.timeSinceStartup; Application.runInBackground = true; }
        try
        {
            if (!launched && EditorApplication.timeSinceStartup - started > 12)
            {
                var panel = UnityEngine.Object.FindFirstObjectByType<OpenPanel>();
                if (panel == null) return;
                panel.OnPlayBtn();
                var map = UnityEngine.Object.FindFirstObjectByType<MapPanel>();
                if (map != null && map.gameObject.activeInHierarchy) map.StartGame();
                launched = true;
                firstFrame = Time.frameCount;
                started = EditorApplication.timeSinceStartup;
            }
            if (launched && EditorApplication.timeSinceStartup - started > 8 && Time.frameCount > firstFrame + 30)
            {
                Directory.CreateDirectory("Reports/IngameRedraw");
                ScreenCapture.CaptureScreenshot(Path.GetFullPath("Reports/IngameRedraw/gameplay.png"));
                Debug.Log("INGAME_REDRAW_PREVIEW advancingFrames=" + (Time.frameCount - firstFrame));
                SessionState.SetBool(Key, false);
                EditorApplication.update -= Tick;
            }
        }
        catch (Exception e)
        {
            Debug.LogException(e);
            SessionState.SetBool(Key, false);
            EditorApplication.update -= Tick;
        }
    }
}
