using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildAndroid
{
    [MenuItem("LAST WORLD/Build Android APK")]
    public static void Build()
    {
        const string output = "build/Android/LAST-WORLD.apk";
        Directory.CreateDirectory("build/Android");

        var scenes = new[] { "Assets/Scenes/Main.unity" };
        foreach (var scene in scenes)
        {
            if (!File.Exists(scene))
                throw new FileNotFoundException("Required scene is missing: " + scene);
        }

        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.androidBuildSystem = AndroidBuildSystem.Gradle;

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result);
        Debug.Log("LAST WORLD APK created: " + output);
    }
}