using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GameDevWare.TextTransform;
using Project.Codegen;
using Project.Codegen.Attributes;
using Project.Codegen.Editor;
using Project.Utility.Extensions;
using Sirenix.Utilities;
using UnityEditor;
using UnityEngine;

public static class CodegenMenu
{
    public static void GenerateUIAnimationEvents(string animationEventName)
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/UIAnimationEvent.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);
        string outputFilePath = Path.GetFullPath("Assets/Project/Scripts/Game/Ui/Tools/Animations/Events/UIAnimationEvent.cs");

        var parameters = new Dictionary<string, string>
        {
            { "newValue", animationEventName },
        };

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath, null, parameters
        );

        if (result == TransformationResult.Success)
        {
            AssetDatabase.Refresh();
        }
    }

    [MenuItem("Last Level/Codegen/Generate Fatality Cheats")]
    private static void GenerateFatalityCheats()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/FatalityCheatButtons.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        string outputFilePath = Path.GetFullPath("Assets/Project/Scripts/Game/Scenes/Battle/Gameplay/PlayerController/Modules/DebugBog/FatalityCheats.cs");

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath
        );

        if (result == TransformationResult.Success)
        {
            Debug.LogError("result: " + result);
            AssetDatabase.Refresh();
        }
    }

    [MenuItem("Last Level/Codegen/Generate Analytics events")]
    private static void GenerateAnalyticsEvents()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/AnalyticsEvent.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        IEnumerable<Type> schemas = Assembly.Load("Project.Editor")
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(AnalyticsSchema), true).Length > 0);

        bool needRefresh = false;

        foreach (Type schema in schemas)
        {
            string eventName = schema.GetNiceName();

            var parameters = new Dictionary<string, string>
            {
                { "templateName", templatePath },
                { "eventName", eventName },
                { "classNamespace", "Project.Services.AnalyticsService" }
            };

            string className = $"{eventName.FromSnakeToPascal()}Event";
            string fullPath = Path.GetFullPath("Assets/Project/Scripts/Game/Services/Analytics/Events/");

            string outputFilePath = Path.Combine(fullPath, $"{className}.cs");

            TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
                outputFilePath,
                null,
                parameters
            );

            needRefresh |= result == TransformationResult.Success;
        }

        if (needRefresh)
        {
            AssetDatabase.Refresh();
        }
    }

    [MenuItem("Last Level/Codegen/Generate Currencies")]
    private static void GenerateCurrencies()
    {
        bool needRefresh = false;

        needRefresh |= GenerateCurrencyNameToIdConverter();
        needRefresh |= GenerateCurrencyIdToNameConverter();
        needRefresh |= GenerateCurrencyName();
        needRefresh |= GenerateCurrencyIdValues();

        if (needRefresh)
        {
            AssetDatabase.Refresh();
        }
    }

    private static bool GenerateCurrencyIdValues()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/CurrencyIdValues.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        List<CurrencySchema> currenciesSchemas = Assembly.Load("Project.Editor")
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(CurrencySchema), true).Length > 0)
            .Select(type => type.GetCustomAttribute<CurrencySchema>())
            .ToList();

        string serializedClientNames = string.Join('/', currenciesSchemas.Select(s => s.ClientName));
        string serializedServerNames = string.Join('/', currenciesSchemas.Select(s => s.ServerName));

        var parameters = new Dictionary<string, string>
        {
            { "templateName", templatePath },
            { "serializedClientNames", serializedClientNames },
            { "serializedServerNames", serializedServerNames }
        };

        string fullPath = Path.GetFullPath("Assets/Project/Scripts/Game/Server/Dom/Shop/Currencies/Codegen");
        string outputFilePath = Path.Combine(fullPath, "CurrencyIdValues.cs");

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath,
            null,
            parameters
        );

        return result == TransformationResult.Success;
    }

    private static bool GenerateCurrencyName()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/CurrencyName.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        List<CurrencySchema> currenciesSchemas = Assembly.Load("Project.Editor")
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(CurrencySchema), true).Length > 0)
            .Select(type => type.GetCustomAttribute<CurrencySchema>())
            .ToList();

        string serializedClientNames = string.Join('/', currenciesSchemas.Select(s => s.ClientName));
        string serializedClientNamesValues = string.Join('/', currenciesSchemas.Select(s => s.ClientId));

        var parameters = new Dictionary<string, string>
        {
            { "templateName", templatePath },
            { "serializedClientNames", serializedClientNames },
            { "serializedClientNamesValues", serializedClientNamesValues }
        };

        string fullPath = Path.GetFullPath("Assets/Project/Scripts/Game/Server/Dom/Shop/Currencies/Codegen");
        string outputFilePath = Path.Combine(fullPath, "CurrencyName.cs");

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath,
            null,
            parameters
        );

        return result == TransformationResult.Success;
    }

    private static bool GenerateCurrencyNameToIdConverter()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/CurrencyNameToIdConverter.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        List<CurrencySchema> currenciesSchemas = Assembly.Load("Project.Editor")
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(CurrencySchema), true).Length > 0)
            .Select(type => type.GetCustomAttribute<CurrencySchema>())
            .ToList();

        string serializedClientNames = string.Join('/', currenciesSchemas.Select(s => s.ClientName));

        var parameters = new Dictionary<string, string>
        {
            { "templateName", templatePath },
            { "serializedClientNames", serializedClientNames }
        };

        string fullPath = Path.GetFullPath("Assets/Project/Scripts/Game/Server/Dom/Shop/Currencies/Codegen");
        string outputFilePath = Path.Combine(fullPath, "CurrencyNameToIdConverter.cs");

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath,
            null,
            parameters
        );

        return result == TransformationResult.Success;
    }

    private static bool GenerateCurrencyIdToNameConverter()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/CurrencyIdToNameConverter.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        List<CurrencySchema> currenciesSchemas = Assembly.Load("Project.Editor")
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(CurrencySchema), true).Length > 0)
            .Select(type => type.GetCustomAttribute<CurrencySchema>())
            .ToList();

        string serializedClientNames = string.Join('/', currenciesSchemas.Select(s => s.ClientName));

        var parameters = new Dictionary<string, string>
        {
            { "templateName", templatePath },
            { "serializedClientNames", serializedClientNames }
        };

        string fullPath = Path.GetFullPath("Assets/Project/Scripts/Game/Server/Dom/Shop/Currencies/Codegen");
        string outputFilePath = Path.Combine(fullPath, "CurrencyIdToNameConverter.cs");

        TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
            outputFilePath,
            null,
            parameters
        );

        return result == TransformationResult.Success;
    }

    [MenuItem("Last Level/Codegen/Generate Network wrappers")]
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

    [MenuItem("Last Level/Codegen/Generate Animator parameters wrappers")]
    private static void GeneratePlayerControllerParams()
    {
        string templatePath = "Project/Scripts/Game/Codegen/Templates/AnimatorParams.tt";
        string templateFullPath = Path.Combine(Application.dataPath, templatePath);

        Settings settings = Resources.Load<Settings>("CodegenSettings");
        bool needRefresh = false;
        foreach (Settings.AnimatorSettings animatorSettings in settings.Animators)
        {
            string controllerPath = AssetDatabase.GetAssetPath(animatorSettings.Prefab);
            string wrapperName = GetWrapperClassName(controllerPath);
            string outputFilePath = Path.Combine(Path.GetFullPath(animatorSettings.GenerationRelativePath), $"{wrapperName}.cs");
            var parameters = new Dictionary<string, string>
            {
                { "controllerPath", controllerPath },
                { "templateName", templatePath },
                { "className", wrapperName },
                { "classNamespace", CodegenUtils.GetNamespaceForPath(animatorSettings.GenerationRelativePath) }
            };

            TransformationResult result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
                outputFilePath,
                null,
                parameters
            );
            needRefresh = needRefresh || result == TransformationResult.Success;
        }

        if (needRefresh)
        {
            AssetDatabase.Refresh();
        }
    }

    private static string GetWrapperClassName(string controllerPath)
    {
        return $"{Path.GetFileNameWithoutExtension(controllerPath)}Params";
    }
}