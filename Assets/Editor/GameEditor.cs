using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;

public class GameEditor : EditorWindow
{
    private static string path = "Assets/Scenes/";
    private static string sceneMenu = "Menu";
    private static string sceneMain = "Main";

    [MenuItem("Game Editor/Open Scene/Menu")]
    public static void OpenSceneMenu()
    {
        EditorSceneManager.OpenScene(path + sceneMenu + ".unity", OpenSceneMode.Single);
    }

    [MenuItem("Game Editor/Open Scene/Main")]
    public static void OpenSceneMain()
    {
        EditorSceneManager.OpenScene(path + sceneMain + ".unity", OpenSceneMode.Single);
    }
}
#endif
