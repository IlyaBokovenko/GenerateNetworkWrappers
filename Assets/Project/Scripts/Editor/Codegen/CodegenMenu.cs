using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GameDevWare.TextTransform;
using Project.Codegen;
using Project.Codegen.Attributes;
using Project.Codegen.Editor;
//using Project.Utility.Extensions;
using Sirenix.Utilities;
using UnityEditor;
using UnityEngine;

public static class CodegenMenu
{

    [MenuItem("Codegen/Generate Network wrappers")]
    private static void GenerateNetworkWrappers()
    {
        Settings settings = Resources.Load<Settings>("CodegenSettings");
        foreach (Settings.NetworkWrapperSettings networkWrappersSettings in settings.NetworkWrappers)
        {
            NetworkWrappersGenerator.Policy policy = networkWrappersSettings.CreatePolicy();
            NetworkWrappersGenerator generator = new NetworkWrappersGenerator(policy);
            generator.Generate();
        }
    }

    private static string GetWrapperClassName(string controllerPath)
    {
        return $"{Path.GetFileNameWithoutExtension(controllerPath)}Params";
    }
}