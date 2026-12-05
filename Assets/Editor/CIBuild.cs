using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CIBuild
{
    private const string ScenePath = "Assets/_Project/Scenes/Game.unity";
    private const string OutputDir = "build";
    private const string OutputApk = OutputDir + "/ZombixClone.apk";

    public static void BuildAndroid()
    {
        if (!File.Exists(ScenePath))
        {
            Debug.LogError("Scene not found: " + ScenePath);
            EditorApplication.Exit(1);
            return;
        }

        Directory.CreateDirectory(OutputDir);
        EditorUserBuildSettings.buildAppBundle = false;

        var options = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = OutputApk,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result == BuildResult.Succeeded)
        {
            Debug.Log("APK OK: " + OutputApk + " (" + summary.totalSize + " bytes)");
        }
        else
        {
            Debug.LogError("Build failed: " + summary.result + " errors=" + summary.totalErrors);
            EditorApplication.Exit(1);
        }
    }
}
