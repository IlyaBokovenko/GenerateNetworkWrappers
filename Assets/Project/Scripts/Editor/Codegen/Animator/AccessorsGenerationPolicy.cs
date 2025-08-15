using System.Linq;

namespace Project.Codegen.Editor.Animator
{
    public interface IParameterGenerationPolicy
    {
        string GenerateDeclaration();
        string GenerateInitialization();
        string GenerateReset();
    }

    public abstract class ParameterGenerationPolicyBase : IParameterGenerationPolicy
    {
        protected string _publicName;
        protected string _wrapperType;
        protected string _constructorParams;
        protected string PrivateName => $"_{char.ToLower(_publicName.First())}{_publicName.Substring(1)}";

        protected ParameterGenerationPolicyBase(string publicName, string wrapperType, string constructorParams)
        {
            _publicName = publicName;
            _wrapperType = wrapperType;
            _constructorParams = constructorParams;
        }
        public abstract string GenerateDeclaration();
        public abstract string GenerateInitialization();

        public abstract string GenerateReset();
    }

    public class SimpleGenerationPolicy : ParameterGenerationPolicyBase
    {
        protected string _defaultValue;
        public SimpleGenerationPolicy(string publicName, string wrapperType, string constructorParams, string defaultValue) 
            : base(publicName, wrapperType, constructorParams)
        {
            _defaultValue = defaultValue;
        }

        public override string GenerateDeclaration()
        {
            return $"public readonly {_wrapperType} {_publicName};";
        }

        public override string GenerateInitialization()
        {
            return $"{_publicName} = new {_wrapperType}({_constructorParams});";
        }

        public override string GenerateReset()
        {
            return $"{_publicName}.Value = {_defaultValue};";
        }
    }

    public class AccessorsGenerationPolicy: ParameterGenerationPolicyBase
    {
        private string _primitiveType;
        protected string _defaultValue;
        
        public AccessorsGenerationPolicy(string publicName, string wrapperType, string primitiveType, string constructorParams, string defaultValue) 
            : base(publicName, wrapperType, constructorParams)
        {
            _primitiveType = primitiveType;
            _defaultValue = defaultValue;
        }

        public override string GenerateDeclaration()
        {
            return $"private readonly {_wrapperType} {PrivateName};\n" +
                   $"public {_primitiveType} {_publicName}\n" +
                   $"{{\n" +
                   $" get => {PrivateName}.Value;\n" +
                   $" set => {PrivateName}.Value = value;\n" +
                   $"}}";
        }

        public override string GenerateInitialization()
        {
            return $"{PrivateName} = new {_wrapperType}({_constructorParams});";
        }
        
        public override string GenerateReset()
        {
            return $"{_publicName} = {_defaultValue};";
        }
    }

    public class TriggerGenerationPolicy : ParameterGenerationPolicyBase, IUpdatable
    {
        public TriggerGenerationPolicy(string publicName, string wrapperType, string constructorParams) 
            : base(publicName, wrapperType, constructorParams)
        {
        }

        public override string GenerateDeclaration()
        {
            return $"private readonly {_wrapperType} {PrivateName};\n" +
                   $"public void {_publicName}() => {PrivateName}.Trigger();\n" +
                   $"public void {_publicName}Consumable() => {PrivateName}.TriggerConsumable();\n" +
                   $"public event Action On{_publicName}\n" +
                   $"{{\n" +
                   $"   add => {PrivateName}.OnTrigger += value;\n" +
                   $"   remove => {PrivateName}.OnTrigger -= value;\n" +
                   $"}}";
        }

        public override string GenerateInitialization()
        {
            return $"{PrivateName} = new {_wrapperType}({_constructorParams});";
        }
        
        public override string GenerateReset()
        {
            return $"{PrivateName}.Reset();";
        }

        public string GenerateUpdate()
        {
            return $"{PrivateName}.Update();";
        }
    }
}