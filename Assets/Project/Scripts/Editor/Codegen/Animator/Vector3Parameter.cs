using Project.Utility.AnimatorUtils;
using UnityEngine;

namespace Project.Codegen.Editor.Animator
{
    public class Vector3Parameter : IParameter
    {
        private readonly SimpleParameter _parameterX;
        private readonly SimpleParameter _parameterY;
        private readonly SimpleParameter _parameterZ;
        private readonly IParameterGenerationPolicy _generationPolicy;

        public Vector3Parameter(SimpleParameter parameterX, SimpleParameter parameterY, SimpleParameter parameterZ)
        {
            _parameterX = parameterX;
            _parameterY = parameterY;
            _parameterZ = parameterZ;
            ParameterUtils.TrySplitToVectorAndComponent(_parameterX.RawName, out var name, out var _);
            
            _generationPolicy = new AccessorsGenerationPolicy(
                ParameterUtils.ConvertName(name),
                nameof(AnimatorVector3),
                nameof(Vector3),
                $"animator, \"{_parameterX.RawName}\", \"{_parameterY.RawName}\", \"{_parameterZ.RawName}\"",
                $"new Vector3({_parameterX.DefaultValue()}, {_parameterY.DefaultValue()}, {_parameterZ.DefaultValue()})");
        }

        public string Declaration => _generationPolicy.GenerateDeclaration();
        public string Initialization => _generationPolicy.GenerateInitialization();
        public string Reset => _generationPolicy.GenerateReset();
        public string Update => null;

        public bool TryMergeWith(SimpleParameter other, out IParameter parameter)
        {
            parameter = null;
            return false;
        }
    }
}