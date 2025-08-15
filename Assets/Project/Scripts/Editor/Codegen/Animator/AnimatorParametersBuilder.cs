using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project.Codegen.Editor.Animator
{
    public class AnimatorParametersBuilder
    {
        private List<AnimatorControllerParameter> _parameters = new List<AnimatorControllerParameter>();

        private List<IParameter> _globalParameters = new List<IParameter>();
        private List<Section> _sections = new List<Section>();

        public void AddParameter(AnimatorControllerParameter parameter)
        {
            _parameters.Add(parameter);
        }

        public Parameters Build()
        {
            var parameters = new Parameters();
            
            foreach (var parameter in _parameters)
            {
                if (ParameterUtils.IsSection(parameter.name, out var sectionName))
                {
                    _sections.Add(new Section(sectionName));
                }
                else
                {
                    var simpleParameter = new SimpleParameter(parameter);
                    if (!TryMerge(simpleParameter))
                    {
                        AppendParameter(simpleParameter);
                    }
                }

            }

            parameters.GlobalParameters = _globalParameters.ToArray();
            parameters.Sections = _sections.ToArray();
            return parameters;
        }

        private void AppendParameter(SimpleParameter simpleParameter)
        {
            if (_sections.Any())
            {
                _sections.Last().parameters.Add(simpleParameter);
            }
            else
            {
                _globalParameters.Add(simpleParameter);
            }
        }

        private bool TryMerge(SimpleParameter simpleParameter)
        {
            if (TryMerge(_globalParameters, simpleParameter))
                return true;

            foreach (var section in _sections)
            {
                if (TryMerge(section.parameters, simpleParameter))
                    return true;
            }

            return false;
        }

        private static bool TryMerge(List<IParameter> parameters, SimpleParameter parameter)
        {
            for (int i = 0; i < parameters.Count; i++)
            {
                if (parameters[i].TryMergeWith(parameter, out var newParameter))
                {
                    parameters[i] = newParameter;
                    return true;
                }
            }

            return false;
        }
    }
}