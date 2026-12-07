using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using SDG.Unturned.Tools;

public static class ExportExampleDrones
{
    private const string BundleName = "example-drones.masterbundle";

    private static string ResolveOutputDir()
    {
        string[] args = Environment.GetCommandLineArgs();
        for (int i = 0; i < args.Length - 1; i++)
        {
            if (string.Equals(args[i], "-exportPath", StringComparison.OrdinalIgnoreCase))
            {
                return args[i + 1];
            }
        }

        string projectRoot = Path.GetDirectoryName(Application.dataPath);
        return Path.Combine(projectRoot, "Mod", "ExampleDrones");
    }

    [MenuItem("Window/Unturned/Export ExampleDrones")]
    public static void Build()
    {
        string outputDir = ResolveOutputDir();

        EditorPrefs.SetBool(BundleName + "_IsMasterBundle", true);
        EditorPrefs.SetString(BundleName + "_ExportPath", outputDir);

        AssetDatabase.RemoveUnusedAssetBundleNames();

        var importer = AssetImporter.GetAtPath("Assets/ExampleDrones/Bundles");
        if (importer != null && importer.assetBundleName != BundleName)
        {
            importer.assetBundleName = BundleName;
            importer.SaveAndReimport();
        }

        Directory.CreateDirectory(outputDir);

        bool hasLinux = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneLinux64);
        bool hasMac = BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneOSX);
        bool multiplatform = hasLinux && hasMac;

        string[] paths = AssetDatabase.GetAssetPathsFromAssetBundle(BundleName);
        Debug.Log("[ExportExampleDrones] Building " + BundleName + " (" + paths.Length + " assets, multiplatform=" + multiplatform + ") -> " + outputDir);
        EditorAssetBundleHelper.Build(BundleName, outputDir, multiplatform);
        Debug.Log("[ExportExampleDrones] Done!");
    }
}
