using System;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Project.Codegen.Editor.Animator
{
    public static class ParameterUtils
    {
        public static string GetWrapperType(AnimatorControllerParameterType type)
        {
            switch (type)
            {
                case AnimatorControllerParameterType.Float:
                    return "AnimatorFloat";
                case AnimatorControllerParameterType.Int:
                    return "AnimatorInt";
                case AnimatorControllerParameterType.Bool:
                    return "AnimatorBool";
                case AnimatorControllerParameterType.Trigger:
                    return "AnimatorTrigger";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
        
        public static string GetPrimitiveType(AnimatorControllerParameterType type)
        {
            switch (type)
            {
                case AnimatorControllerParameterType.Float:
                    return "float";
                case AnimatorControllerParameterType.Int:
                    return "int";
                case AnimatorControllerParameterType.Bool:
                    return "bool";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public static bool IsSection(string name, out string sectionName)
        {
            var match = Regex.Match(name, "\\s*-+\\s*([^-]+)\\s*-+\\s*");
            if (!match.Success)
            {
                sectionName = null;
                return false;
            }

            var rawName = match.Groups[1].Value;
            sectionName = ConvertName(rawName);
            return true;
        }

        public static string ConvertName(string name)
        {
            var last = name.Split('.').Last();
            var elements = last.Split(new[] {" "}, StringSplitOptions.RemoveEmptyEntries);
            var final = string.Join("", elements.Select(s => char.ToUpper(s.First()) + s.Substring(1)));
            return final;
        }

        public static bool TrySplitToVectorAndComponent(string name, out string paramName, out string vectorComponentName)
        {
            var match = Regex.Match(name, "^(.*)\\s+([X|Y|Z])\\s*$", RegexOptions.IgnoreCase);
            if (!match.Success)
            {
                paramName = null;
                vectorComponentName = null;
                return false;
            }
            else
            {
                paramName = match.Groups[1].Value;
                vectorComponentName = match.Groups[2].Value.ToUpper();
                return true;
            }
        }
    }
}