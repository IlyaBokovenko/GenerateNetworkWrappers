using System;
using System.Globalization;
using UnityEngine;

namespace Project.Codegen.Editor.Animator
{
    public class SimpleParameter : IParameter
    {
        private readonly AnimatorControllerParameter _parameter;
        private readonly IParameterGenerationPolicy _generationPolicy;

        public string RawName => _parameter.name;
        public string Declaration => _generationPolicy.GenerateDeclaration();
        public string Initialization => _generationPolicy.GenerateInitialization();
        public string Reset => _generationPolicy.GenerateReset();
        public string Update => (_generationPolicy as IUpdatable)?.GenerateUpdate();

        public SimpleParameter(AnimatorControllerParameter parameter)
        {
            _parameter = parameter;

            if (parameter.type == AnimatorControllerParameterType.Trigger)
                _generationPolicy = new TriggerGenerationPolicy(
                    ParameterUtils.ConvertName(parameter.name),
                    ParameterUtils.GetWrapperType(parameter.type),
                    $"animator, \"{parameter.name}\"");
            else
                _generationPolicy = new AccessorsGenerationPolicy(
                    ParameterUtils.ConvertName(parameter.name),
                    ParameterUtils.GetWrapperType(parameter.type),
                    ParameterUtils.GetPrimitiveType(parameter.type),
                    $"animator, \"{parameter.name}\"",
                    DefaultValue());
        }

        public bool TryMergeWith(SimpleParameter other, out IParameter parameter)
        {
            parameter = null;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(RawName, out var paramName1, out var vectorComponentName1))
                return false;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(other.RawName, out var paramName2, out var vectorComponentName2))
                return false;

            if (paramName1 != paramName2)
                return false;

            if (vectorComponentName1 == "Z" || vectorComponentName2 == "Z")
            {
                parameter = Vector3ParameterBuilder.FromZComponent(this);
                return true;
            }

            var parX = vectorComponentName1 == "X" ? this : other;
            var parY = vectorComponentName1 == "X" ? other : this;
            parameter = new Vector2Parameter(parX, parY);
            return true;
        }

        public string DefaultValue()
        {
            NumberFormatInfo nfi = new NumberFormatInfo {NumberDecimalSeparator = "."};

            switch (_parameter.type)
            {
                case AnimatorControllerParameterType.Float:
                    return string.Format(nfi, "{0:R}f", _parameter.defaultFloat);
                case AnimatorControllerParameterType.Int:
                    return _parameter.defaultInt.ToString();
                case AnimatorControllerParameterType.Bool:
                    return _parameter.defaultBool.ToString().ToLower();
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}