using Project.Utility.AnimatorUtils;
using UnityEngine;

namespace Project.Codegen.Editor.Animator
{
    public class Vector2Parameter : IParameter
    {
        private readonly SimpleParameter _parameterX;
        private readonly SimpleParameter _parameterY;
        private readonly IParameterGenerationPolicy _generationPolicy;

        public Vector2Parameter(SimpleParameter parameterX, SimpleParameter parameterY)
        {
            _parameterX = parameterX;
            _parameterY = parameterY;
            ParameterUtils.TrySplitToVectorAndComponent(_parameterX.RawName, out var name, out var _);
            
            _generationPolicy = new AccessorsGenerationPolicy(
                ParameterUtils.ConvertName(name),
                nameof(AnimatorVector2),
                nameof(Vector2),
                $"animator, \"{_parameterX.RawName}\", \"{_parameterY.RawName}\"",
                $"new Vector2({_parameterX.DefaultValue()}, {_parameterY.DefaultValue()})");
        }

        public string Declaration => _generationPolicy.GenerateDeclaration();
        public string Initialization => _generationPolicy.GenerateInitialization();
        public string Reset => _generationPolicy.GenerateReset();
        public string Update => null;

        public bool TryMergeWith(SimpleParameter other, out IParameter parameter)
        {
            parameter = null;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(_parameterX.RawName, out var paramName1, out var _))
                return false;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(other.RawName, out var paramName2, out var vectorComponentName2))
                return false;
            
            if (paramName1 != paramName2)
                return false;

            if (vectorComponentName2 == "Z")
            {
                parameter = new Vector3Parameter(_parameterX, _parameterY, other);
                return true;
            }
            else if (vectorComponentName2 == "X" || vectorComponentName2 == "Y")
            {
                throw new System.InvalidOperationException($"Double {vectorComponentName2} component in {paramName1} vector");
            }
            else
                throw new System.InvalidOperationException($"Unknown component name {vectorComponentName2}");
        }
    }
}