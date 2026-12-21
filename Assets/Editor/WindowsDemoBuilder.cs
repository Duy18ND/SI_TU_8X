using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace SiTu8X.EditorTools
{
    /// <summary>
    /// T34: builds the Windows demo into Builds/SiTu8X_Demo. Batchmode:
    /// Unity -batchmode -quit -projectPath . -executeMethod SiTu8X.EditorTools.WindowsDemoBuilder.Build
    /// </summary>
    public static class WindowsDemoBuilder
    {
        private const string OutputFolder = "Builds/SiTu8X_Demo";
        private const string ExeName = "SiTu8X.exe";

        [MenuItem("SiTu8X/Build Windows Demo (.exe)")]
        public static void Build()
        {
            string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
            if (scenes.Length == 0) throw new Exception("[Build] No scene enabled in Build Settings.");

            foreach (string scene in scenes) CheckNoEmbeddedScripts(scene);

            if (Directory.Exists(OutputFolder)) Directory.Delete(OutputFolder, recursive: true);

            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = Path.Combine(OutputFolder, ExeName),
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });

            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[Build] Failed: {report.summary.result}, {report.summary.totalErrors} errors.");
            }

            Debug.Log($"[Build] OK {report.summary.outputPath}, {report.summary.totalSize / (1024 * 1024)} MB, " +
                      $"{report.summary.totalWarnings} warnings, {report.summary.totalTime.TotalSeconds:F0}s.");
        }

        /// <summary>
        /// A component whose class name differs from its file name gets its script embedded in the scene (!u!115).
        /// The Editor plays such a scene, but the player crashes on start with "level0 is corrupted".
        /// </summary>
        private static void CheckNoEmbeddedScripts(string scenePath)
        {
            Match embedded = Regex.Match(File.ReadAllText(scenePath), @"^--- !u!115 .*?m_ClassName: (\w+)",
                RegexOptions.Multiline | RegexOptions.Singleline);
            if (embedded.Success)
            {
                throw new Exception($"[Build] {scenePath}: move class {embedded.Groups[1].Value} to its own file " +
                                    "with the same name, then add the component again.");
            }
        }
    }
}
