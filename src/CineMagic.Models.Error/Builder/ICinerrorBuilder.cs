namespace CineMagic.Models.Error.Builder
{
    public interface ICinerrorBuilder
    {
        IWithCinerrorCodeBuilder WithErrorMessage(string message);
    }

    public interface IWithCinerrorCodeBuilder
    {
        ICompleteBuild WithCinerrorCode(CinerrorCode metadata);       
    }

    public interface ICompleteBuild
    {
        Cinerror Build();
    }
}
