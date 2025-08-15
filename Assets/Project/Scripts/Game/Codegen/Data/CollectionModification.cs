namespace Project.Codegen.Data
{
    public enum CollectionModification
    {
        Add,
        Delete,
        Change
    }
    
    public delegate void CollectionModificationDelegate<TKey, TValue>(CollectionModification change, TKey[] keys, TValue[] values);
}