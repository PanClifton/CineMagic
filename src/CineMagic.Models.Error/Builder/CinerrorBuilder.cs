namespace CineMagic.Models.Error.Builder
{
    public class CinerrorBuilder : ICinerrorBuilder, IWithCinerrorCodeBuilder, ICompleteBuild
    {
        private string _message = string.Empty;

        private readonly Dictionary<string, object> _metadata = new();

        public IWithCinerrorCodeBuilder WithErrorMessage(string message)
        {
            _message = message;
           return this;
        }

        public ICompleteBuild WithCinerrorCode(CinerrorCode metadata)
        {
            _metadata.Add(Cinerror.CinerrorCodeKey, metadata);
            return this;
        }

        public Cinerror Build()
        {
            return new Cinerror(_message, _metadata);
        }       
    }  
}
