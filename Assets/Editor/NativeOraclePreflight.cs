using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
public static class NativeOraclePreflight {
 public static void Verify() {
  if(Application.companyName!="SVPlanetOracleIsolation" || Application.productName!="CB-A01-20261010") throw new System.Exception("Isolation identity mismatch");
  Debug.Log("A01_ISOLATION "+Application.companyName+" / "+Application.productName+" / "+Application.persistentDataPath);
  EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
  Debug.Log("A01_PREFLIGHT_OK version="+Application.unityVersion+" scene="+UnityEngine.SceneManagement.SceneManager.GetActiveScene().path);
 }
}
