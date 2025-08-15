using System;

namespace Project.Codegen.Attributes
{
    [AttributeUsage(AttributeTargets.Interface)]
    public class Schema : Attribute
    {
        public string Entity { get; }

        public Schema(string entity)
        {
            Entity = entity;
        }
    }
}