using System;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEditor.Animations;
using UnityEngine;

namespace Project.Codegen.Editor
{
    [CreateAssetMenu(menuName = "Codegen/Settings", fileName = "CodegenSettings")]
    public class Settings : ScriptableObject
    {
        public NetworkWrapperSettings[] NetworkWrappers;

        [Serializable]
        public struct NetworkWrapperSettings
        {
            [SerializeField]
            private string schemasAssembly;
            [FolderPath(ParentFolder = "Assets/Project/Scripts", RequireExistingPath = true)]
            [SerializeField]
            private string templatesPath;
            [FolderPath(ParentFolder = "Assets/Project/Scripts", RequireExistingPath = false)]
            [SerializeField]
            private string contractPath;
            [FolderPath(ParentFolder = "Assets/Project/Scripts", RequireExistingPath = false)]
            [SerializeField]
            private string contractInternalPath;
            [FolderPath(ParentFolder = "Assets/Project/Scripts", RequireExistingPath = false)]
            [SerializeField]
            private string modelPath;
            [FolderPath(ParentFolder = "Assets/Project/Scripts", RequireExistingPath = false)]
            [SerializeField]
            private string wrappersPath;

            public NetworkWrappersGenerator.Policy CreatePolicy()
            {
                NetworkWrappersGenerator.Policy policy = new NetworkWrappersGenerator.Policy
                {
                    schemasAssembly = Assembly.Load(schemasAssembly),
                    templatesPath = Path(templatesPath),
                    contractPath = Path(contractPath),
                    contractInternalPath = Path(contractInternalPath),
                    modelPath = Path(modelPath),
                    wrappersPath = Path(wrappersPath),
                };

                return policy;
            }

            private string Path(string path)
            {
                return "Project/Scripts/" + path;
            }
        }
    }
}