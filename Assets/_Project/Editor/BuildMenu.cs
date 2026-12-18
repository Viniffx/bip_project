using System;
using System.IO;
using System.Linq;
using System.Globalization;
using Stopwatch = System.Diagnostics.Stopwatch;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildMenu
{
    private const string MenuPath = "bip_project/Build/Beta Windows";
    private const string MainMenuScenePath = "Assets/Scenes/MainMenu.unity";
    private const string MainScenePath = "Assets/Scenes/SampleScene.unity";
    private const string OutputDirectory = "Builds/BIP_Beta_0.9";
    private const string OutputFileName = "BIP.exe";

    [MenuItem(MenuPath)]
    private static void BuildBetaWindows()
    {
        if (!EditorSceneManager.SaveOpenScenes())
        {
            Debug.LogError("Build Beta Windows cancelado: não foi possível salvar todas as cenas abertas.");
            return;
        }

        string[] scenePaths = { MainMenuScenePath, MainScenePath };
        string[] missingScenes = scenePaths
            .Where(path => AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            .ToArray();

        if (missingScenes.Length > 0)
        {
            string missingList = string.Join("\n", missingScenes);
            Debug.LogError(
                "Build Beta Windows cancelado. As cenas configuradas não foram encontradas:\n" +
                missingList +
                "\n\nConfira os caminhos das cenas em Assets/Scenes.");
            return;
        }

        EditorBuildSettings.scenes = scenePaths
            .Select(path => new EditorBuildSettingsScene(path, true))
            .ToArray();

        PlayerSettings.productName = "BIP – A Última Centelha";
        PlayerSettings.bundleVersion = "0.9.0-beta";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        EditorUserBuildSettings.development = false;

        string outputDirectory = Path.GetFullPath(
            Path.Combine(Directory.GetCurrentDirectory(), OutputDirectory));
        string outputPath = Path.Combine(outputDirectory, OutputFileName);

        try
        {
            Directory.CreateDirectory(outputDirectory);

            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = scenePaths,
                locationPathName = outputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            Stopwatch stopwatch = Stopwatch.StartNew();
            BuildReport report = BuildPipeline.BuildPlayer(options);
            stopwatch.Stop();

            BuildSummary summary = report.summary;
            string elapsed = stopwatch.Elapsed.ToString(
                @"hh\:mm\:ss\.fff",
                CultureInfo.InvariantCulture);
            string size = FormatSize(summary.totalSize);

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log(
                    $"Build Beta Windows concluído.\nArquivo: {outputPath}\n" +
                    $"Tempo: {elapsed}\nTamanho: {size}");
            }
            else
            {
                Debug.LogError(
                    $"Build Beta Windows falhou ({summary.result}).\n" +
                    $"Tempo: {elapsed}\nTamanho: {size}\n{report.SummarizeErrors()}");
            }
        }
        catch (Exception exception)
        {
            Debug.LogError($"Build Beta Windows falhou em '{outputPath}'.\n{exception}");
        }
    }

    [MenuItem(MenuPath, true)]
    private static bool CanBuildBetaWindows()
    {
        return !EditorApplication.isPlayingOrWillChangePlaymode;
    }

    private static string FormatSize(double bytes)
    {
        double mebibytes = bytes / (1024d * 1024d);
        return $"{mebibytes:0.00} MiB ({bytes:N0} bytes)";
    }
}
