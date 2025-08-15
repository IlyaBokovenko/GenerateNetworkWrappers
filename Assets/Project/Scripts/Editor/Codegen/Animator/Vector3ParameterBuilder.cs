using System;

namespace Project.Codegen.Editor.Animator
{
    public class Vector3ParameterBuilder : IParameter
    {
        private SimpleParameter _parameterX;
        private SimpleParameter _parameterY;
        private SimpleParameter _parameterZ;
        
        public string Declaration => throw new System.NotImplementedException();

        public string Initialization => throw new System.NotImplementedException();

        public string Reset => throw new System.NotImplementedException();

        public string Update => throw new System.NotImplementedException();

        public static Vector3ParameterBuilder FromZComponent(SimpleParameter zParameter)
        {
            return new Vector3ParameterBuilder { _parameterZ = zParameter };
        }
        
        private Vector3ParameterBuilder()
        {
        }

        public bool TryMergeWith(SimpleParameter other, out IParameter parameter)
        {
            parameter = null;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(_parameterZ.RawName, out var paramName1, out var _))
                return false;
            
            if(!ParameterUtils.TrySplitToVectorAndComponent(other.RawName, out var paramName2, out var vectorComponentName2))
                return false;

            if (paramName1 != paramName2)
                return false;

            if (vectorComponentName2 == "X")
            {
                if (_parameterX != null)
                    throw new InvalidOperationException($"Double X component in {paramName1} vector");
                
                _parameterX = other;
                parameter = _parameterY != null ? new Vector3Parameter(_parameterX, _parameterY, _parameterZ) : this;
                return true;
            }
            if (vectorComponentName2 == "Y")
            {
                if (_parameterY != null)
                    throw new InvalidOperationException($"Double Y component in {paramName1} vector");
                
                _parameterY = other;
                parameter = _parameterX != null ? new Vector3Parameter(_parameterX, _parameterY, _parameterZ) : this;
                return true;
            }
            else if (vectorComponentName2 == "Z")
            {
                throw new InvalidOperationException($"Double Z component in {paramName1} vector");
            }
            else
            {
                throw new InvalidOperationException($"Unknown component {vectorComponentName2} in {paramName1} vector");
            }
        }
    }
}