using System;

namespace Project.Codegen.Attributes
{
    [AttributeUsage(AttributeTargets.GenericParameter)]
    public class NameAttribute : Attribute
    {
        public string Name { get; }

        public NameAttribute(string name)
        {
            Name = name;
        }
    }
}