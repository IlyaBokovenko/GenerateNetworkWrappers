using System;

namespace Project.Codegen.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class PackToEnum : Attribute
    {
        public string Enum { get; }

        public PackToEnum(string @enum)
        {
            Enum = @enum;
        }
    }
}