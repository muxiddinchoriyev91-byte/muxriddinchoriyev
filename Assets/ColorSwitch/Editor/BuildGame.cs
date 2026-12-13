using System;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

// Sahnani tayyorlaydi va Android uchun APK yig'adi.
public static class BuildGame
{
    const string ScenePath = "Assets/ColorSwitch/Scenes/Main.unity";

    [MenuItem("Color Switch/APK yig'ish")]
    public static void Apk()
    {
        CreateScene();

        PlayerSettings.productName = "Color Switch";
        PlayerSettings.companyName = "Choriyev Muhriddin";
        PlayerSettings.bundleVersion = "1.0";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.choriyev.colorswitch");
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        AssetDatabase.SaveAssets();

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = "Build/ColorSwitch.apk",
            target = BuildTarget.Android
        });

        Debug.Log("BUILD RESULT: " + report.summary.result + " errors=" + report.summary.totalErrors);
        if (report.summary.result != BuildResult.Succeeded)
            throw new Exception("APK yig'ilmadi");
    }

    static void CreateScene()
    {
        if (System.IO.File.Exists(ScenePath)) return;

        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var cameraObject = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener));
        cameraObject.tag = "MainCamera";
        cameraObject.transform.position = new Vector3(0f, 0f, -10f);
        var cam = cameraObject.GetComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = 8f;
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color32(24, 24, 32, 255);
        new GameObject("GameManager").AddComponent<GameManager>();

        System.IO.Directory.CreateDirectory("Assets/ColorSwitch/Scenes");
        EditorSceneManager.SaveScene(scene, ScenePath);
    }
}
