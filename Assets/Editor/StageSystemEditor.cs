using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(StageSystem))]
public class StageSystemEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        var stageSystem = (StageSystem)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Reset Tutorial", GUILayout.Height(30)))
        {
            stageSystem.ResetTutorial();
        }
    }
}

