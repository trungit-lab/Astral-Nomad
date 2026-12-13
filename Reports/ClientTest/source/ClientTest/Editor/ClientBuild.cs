// TEMPORARY: Windows player build for the client test.
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ClientBuild
{
    public static void Windows()
    {
        var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var opts = new BuildPlayerOptions { scenes = scenes, locationPathName = "D:/Unity/Builds/ClientTest/ClientTest.exe", target = BuildTarget.StandaloneWindows64, options = BuildOptions.None };
        var rep = BuildPipeline.BuildPlayer(opts);
        Debug.Log("[CT-BUILD] result=" + rep.summary.result + " errors=" + rep.summary.totalErrors + " warnings=" + rep.summary.totalWarnings + " size=" + rep.summary.totalSize + " time=" + rep.summary.totalTime);
        EditorApplication.Exit(rep.summary.result == BuildResult.Succeeded ? 0 : 3);
    }
}
