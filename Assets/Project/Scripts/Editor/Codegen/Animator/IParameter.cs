namespace Project.Codegen.Editor.Animator
{
    public interface IParameter
    {
        string Declaration { get; }
        string Initialization { get; }
        string Reset { get; }
        string Update { get; }

        bool TryMergeWith(SimpleParameter other, out IParameter parameter);
    }
}