namespace CineMagic.Common.Utils.Factory
{
    public interface IFactory<TKey, TValue> 
        where TValue : class
        where TKey : notnull
    {        
        void Register(TKey key, TValue value);
        TValue Build(TKey key);
    }
}
