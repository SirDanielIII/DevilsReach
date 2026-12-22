using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class DevilsReachBuild
{
    [MenuItem("Build/Devil's Reach/Windows")]
    public static void Windows()
    {
        Build(BuildTarget.StandaloneWindows64, Path.Combine(OutputDirectory("Windows"), "ABIGAIL.exe"));
    }

    [MenuItem("Build/Devil's Reach/Web")]
    public static void Web()
    {
        Build(BuildTarget.WebGL, OutputDirectory("WebGL"));
    }

    private static string OutputDirectory(string platform)
    {
        string path = Environment.GetEnvironmentVariable("DEVILS_REACH_BUILD_DIR");
        if (string.IsNullOrWhiteSpace(path))
            path = Path.Combine(Application.dataPath, "..", "..", "Builds", platform);
        return Directory.CreateDirectory(path).FullName;
    }

    private static void Build(BuildTarget target, string output)
    {
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
            locationPathName = output,
            target = target,
            options = BuildOptions.None
        });

        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException($"{target} build {report.summary.result} with {report.summary.totalErrors} errors.");
    }
}

// Unity invokes this callback on the scene copy being packaged, and also during Play Mode.
public sealed class WebQuitButtonProcessor : IProcessSceneWithReport
{
    public int callbackOrder => 0;

    public void OnProcessScene(Scene scene, BuildReport report)
    {
        if (report == null || report.summary.platform != BuildTarget.WebGL)
            return;

        foreach (var root in scene.GetRootGameObjects())
        foreach (var button in root.GetComponentsInChildren<Button>(true))
        {
            for (int i = 0; i < button.onClick.GetPersistentEventCount(); i++)
            {
                if (button.onClick.GetPersistentMethodName(i) != "QuitGame")
                    continue;

                button.gameObject.SetActive(false);
                Debug.Log($"WebGL: hid QuitGame in {scene.path}");
                break;
            }
        }
    }
}
