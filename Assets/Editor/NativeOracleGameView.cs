using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

[InitializeOnLoad]
public static class NativeOracleGameView
{
    static double started;
    static NativeOracleGameView() { if(SessionState.GetBool("A01_NATIVE_CAPTURE",false)) EditorApplication.update+=Capture; }
    public static void Start()
    {
        if(Application.companyName!="SVPlanetOracleIsolation" || Application.productName!="CB-A01-20261010") throw new Exception("Wrong isolated identity");
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity");
        SetSize();
        SessionState.SetBool("A01_NATIVE_CAPTURE",true);
        EditorApplication.EnterPlaymode();
    }
    public static void SetSize()
    {
        var assembly=typeof(Editor).Assembly;
        var sizesType=assembly.GetType("UnityEditor.GameViewSizes");
        var sizes=sizesType.GetProperty("instance",BindingFlags.Public|BindingFlags.Static|BindingFlags.FlattenHierarchy).GetValue(null);
        var groupMethod=sizesType.GetMethod("GetGroup");
        var group=groupMethod.Invoke(sizes,new object[]{Enum.ToObject(groupMethod.GetParameters()[0].ParameterType,0)});
        var sizeType=assembly.GetType("UnityEditor.GameViewSize");
        var modeType=assembly.GetType("UnityEditor.GameViewSizeType");
        var size=Activator.CreateInstance(sizeType,BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance,null,new object[]{Enum.ToObject(modeType,1),1080,1920,"A01 Native 1080x1920"},null);
        group.GetType().GetMethod("AddCustomSize").Invoke(group,new[]{size});
        int builtin=(int)group.GetType().GetMethod("GetBuiltinCount").Invoke(group,null);
        int custom=(int)group.GetType().GetMethod("GetCustomCount").Invoke(group,null);
        var viewType=assembly.GetType("UnityEditor.GameView");
        var view=EditorWindow.GetWindow(viewType); view.Show();
        viewType.GetProperty("selectedSizeIndex",BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance).SetValue(view,builtin+custom-1);
        view.Focus();
    }
    static void Capture()
    {
        if(!EditorApplication.isPlaying || EditorApplication.isCompiling) { started=0; return; }
        if(started==0) started=EditorApplication.timeSinceStartup;
        if(EditorApplication.timeSinceStartup-started<8) return;
        Directory.CreateDirectory("NativeCaptures");
        ScreenCapture.CaptureScreenshot(Path.GetFullPath("NativeCaptures/source-home.png"));
        Debug.Log("A01_NATIVE_CAPTURE_REQUEST screen="+Screen.width+"x"+Screen.height+" profile="+Application.persistentDataPath);
        foreach(var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            var scaler=canvas.GetComponent<UnityEngine.UI.CanvasScaler>();
            Debug.Log("A01_CANVAS "+canvas.name+" active="+canvas.gameObject.activeInHierarchy+" mode="+canvas.renderMode+" camera="+canvas.worldCamera+" scale="+canvas.scaleFactor+" ref="+(scaler!=null?scaler.referenceResolution:Vector2.zero));
        }
        SessionState.SetBool("A01_NATIVE_CAPTURE",false); EditorApplication.update-=Capture;
    }
}
