using System;

namespace Project.Codegen.Editor.Network
{
    public class SchemaParsingException : Exception
    {
        public SchemaParsingException(string message) : base(message)
        {
        }
    }
}