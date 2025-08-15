using System.Collections.Generic;

namespace Project.Codegen.Editor.Animator
{
    public interface ISection
    {
        string Name { get; }
        IEnumerable<IParameter> Parameters { get; }
    }

    public class Section : ISection
    {
        public string Name { get; }
        public IEnumerable<IParameter> Parameters => parameters;

        public List<IParameter> parameters = new List<IParameter>();

        public Section(string name)
        {
            Name = name;
        }
    }
    
    
}