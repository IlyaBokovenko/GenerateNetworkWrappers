using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using GameDevWare.TextTransform;
using Project.Codegen;
using Project.Codegen.Attributes;
using Project.Codegen.Editor.Network;
using UnityEditor;
using UnityEngine;

public class NetworkWrappersGenerator
{
    private Policy _policy;

    public NetworkWrappersGenerator(Policy policy)
    {
        _policy = policy;
    }

    public void Generate()
    {
        foreach (var stateSchema in GetStateSchemas())
        {
            Generate(stateSchema);
        }
    }

    private void Generate(Type stateSchema)
    {
        bool needRefresh = false;
        
        var parserPolicy = new NetworkSchemaParser.Policy(stateSchema);
        var parser = new NetworkSchemaParser(parserPolicy);

        bool succeed = Generate("IEntitySyncedStateReadonly.tt",
            _policy.contractPath, 
            $"I{parser.GetEntityName()}SyncedStateReadonly.cs",
            parserPolicy
            );
        needRefresh |= succeed;
        
        succeed = Generate("IEntitySyncedState.tt",
            _policy.contractInternalPath, 
            $"I{parser.GetEntityName()}SyncedState.cs",
            parserPolicy,
            new []
            {
                CodegenUtils.GetNamespaceForPath(_policy.contractPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("EntitySyncedState.tt",
            _policy.modelPath, 
            $"{parser.GetEntityName()}SyncedState.cs",
            parserPolicy,
            new []
            {
                CodegenUtils.GetNamespaceForPath(_policy.contractPath), 
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("EntityCommandCodes.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}CommandCodes.cs",
            parserPolicy);
        needRefresh |= succeed;

        succeed = Generate("EntityStateSender.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}SyncedStateSender.cs",
            parserPolicy,
            new[]
            {
                CodegenUtils.GetNamespaceForPath(_policy.modelPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("EntityStateReceiver.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}SyncedStateReceiver.cs",
            parserPolicy,
            new[]
            {
                CodegenUtils.GetNamespaceForPath(_policy.modelPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("IEntityCommands.tt",
            _policy.contractPath,
            $"I{parser.GetEntityName()}Commands.cs",
            parserPolicy);
        needRefresh |= succeed;
        
        succeed = Generate("EntityCommandsSender.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}CommandsSender.cs",
            parserPolicy,
            new[]
            {
                CodegenUtils.GetNamespaceForPath(_policy.modelPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("EntityCommandsReceiver.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}CommandsReceiver.cs",
            parserPolicy,
            new[]
            {
                CodegenUtils.GetNamespaceForPath(_policy.modelPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;
        
        succeed = Generate("EntityHotSwappingAdaptor.tt",
            _policy.wrappersPath,
            $"{parser.GetEntityName()}HotSwappingAdaptor.cs",
            parserPolicy,
            new[]
            {
                CodegenUtils.GetNamespaceForPath(_policy.modelPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractPath),
                CodegenUtils.GetNamespaceForPath(_policy.contractInternalPath)
            });
        needRefresh |= succeed;

        if (needRefresh)
        {
            AssetDatabase.Refresh();
        }

        bool Generate(string template, string outputFolder, string outputFilename, NetworkSchemaParser.Policy policy, string[] additionalNamespaces = null)
        {
            var templateFullPath = Path.Combine(Application.dataPath, _policy.templatesPath, template);
            var outputFilePath = Path.Combine(Application.dataPath, outputFolder, outputFilename);
            var parameters = new Dictionary<string, string>
            {
                {"templateName", template},
                {"schemaAssemblyName", policy.SchemaAssemblyName},
                {"schemaTypeName", policy.SchemaTypeName},
                {"entityNamespace", CodegenUtils.GetNamespaceForPath(outputFolder)},
                {"contractNamespace", CodegenUtils.GetNamespaceForPath(_policy.contractPath)},
                {"additionalNamespaces", string.Join(";", additionalNamespaces??new string[]{})}
            };
            
            var result = UnityTemplateGenerator.RunForTemplate(templateFullPath,
                outputFilePath,
                null,
                parameters
            );

            return result == TransformationResult.Success;
        }
    }

    private IEnumerable<Type> GetStateSchemas()
    {
        return _policy.schemasAssembly
            .GetTypes()
            .Where(type => type.GetCustomAttributes(typeof(Schema), true).Length > 0);
    }
    


    public struct Policy
    {
        public Assembly schemasAssembly;
        public string templatesPath;
        public string contractPath;
        public string contractInternalPath;
        public string modelPath;
        public string wrappersPath;
    }
}
