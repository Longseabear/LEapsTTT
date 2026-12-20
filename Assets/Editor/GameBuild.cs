using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// CLI entry point. Does not modify the user's Build Settings scene list.
public static class GameBuild
{
    public static void Windows()
    {
        var report = BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/SampleScene.unity" },
            "Builds/Windows/TicTacToe.exe",
            BuildTarget.StandaloneWindows64,
            BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException($"Windows build {report.summary.result}, errors={report.summary.totalErrors}");
        Debug.Log($"Windows build succeeded: {report.summary.outputPath}");
    }
}
