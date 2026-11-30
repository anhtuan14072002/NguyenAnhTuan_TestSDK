using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class SdkDemoBuild
{
    [MenuItem("SDK Demo/Build Android APK")]
    public static void BuildApk()
    {
        Directory.CreateDirectory("Builds");
        EditorUserBuildSettings.buildAppBundle = false;
        var report = BuildPipeline.BuildPlayer(
            new[] { "Assets/_Project/Scenes/TestSDK.unity" },
            "Builds/SDK-Demo.apk", BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Android build failed: {report.summary.result}");

        Debug.Log($"Demo APK built at {report.summary.outputPath}");
    }
}
