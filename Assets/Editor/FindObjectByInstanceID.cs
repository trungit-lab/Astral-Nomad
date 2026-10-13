using UnityEditor;
using UnityEngine;

public class FindObjectByInstanceID : EditorWindow
{
    private int instanceID;
    private Object foundObject;

    [MenuItem("Tools/Find Object by InstanceID")]
    public static void ShowWindow()
    {
        GetWindow<FindObjectByInstanceID>("Find Object by InstanceID");
    }

    private void OnGUI()
    {
        GUILayout.Label("Enter InstanceID", EditorStyles.boldLabel);
        instanceID = EditorGUILayout.IntField("InstanceID:", instanceID);

        if (GUILayout.Button("Find Object"))
        {
            foundObject = EditorUtility.InstanceIDToObject(instanceID);
            if (foundObject != null)
            {
                EditorGUIUtility.PingObject(foundObject);
                Debug.Log($"Found Object: {foundObject.name}");
            }
            else
            {
                Debug.LogError("No object found with the given InstanceID.");
            }
        }

        if (foundObject != null)
        {
            EditorGUILayout.ObjectField("Found Object", foundObject, typeof(Object), true);
        }
    }
}
