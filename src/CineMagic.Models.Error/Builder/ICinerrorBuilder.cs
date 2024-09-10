namespace CineMagic.Models.Error.Builder
{
    public interface ICinerrorBuilder
    {
        IWithMetadataBuilder WithErrorMessage(string message);
    }

    public interface IWithMetadataBuilder
    {
        IWithMetadataBuilder WithMatdata(string key, object metadata);
        Cinerror Build();
    }
}
