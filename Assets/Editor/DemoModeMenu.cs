using NQTrung;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Tools > A01 menu for the demo mode in <see cref="DemoErrorGuard"/>.
/// The toggle takes effect the next time you press Play.
/// </summary>
public static class DemoModeMenu
{
    const string ToggleItem = "Tools/A01/Demo Mode (errors to log file)";
    const string OpenLogItem = "Tools/A01/Open demo_errors.log";

    [MenuItem(ToggleItem, false, 1)]
    static void Toggle()
    {
        bool on = !EditorPrefs.GetBool(DemoErrorGuard.EditorPrefKey, true);
        EditorPrefs.SetBool(DemoErrorGuard.EditorPrefKey, on);
        Debug.Log("A01 Demo Mode " + (on ? "ON: errors in Play mode go to demo_errors.log, not the Console." : "OFF: errors show in the Console as usual.")
                  + (EditorApplication.isPlaying ? " Takes effect next time you press Play." : ""));
    }

    [MenuItem(ToggleItem, true)]
    static bool ToggleValidate()
    {
        Menu.SetChecked(ToggleItem, EditorPrefs.GetBool(DemoErrorGuard.EditorPrefKey, true));
        return true;
    }

    [MenuItem(OpenLogItem, false, 2)]
    static void OpenLog()
    {
        string path = System.IO.Path.Combine(Application.persistentDataPath, "demo_errors.log");
        if (System.IO.File.Exists(path))
            EditorUtility.RevealInFinder(path);
        else
            Debug.Log("No demo_errors.log yet at " + path);
    }
}
