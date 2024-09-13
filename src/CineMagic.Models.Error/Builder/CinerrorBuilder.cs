namespace CineMagic.Models.Error.Builder
{
    public sealed class CinerrorBuilder : ICinerrorBuilder, IWithCinerrorCodeBuilder, ICompleteBuild
    {
        private string _message = string.Empty;

        private readonly Dictionary<string, object> _metadata = new();

        public IWithCinerrorCodeBuilder WithErrorMessage(string message)
        {
            _message = message;
           return this;
        }

        public ICompleteBuild WithCinerrorCode(CinerrorCode code)
        {
            _metadata.Add(Cinerror.CinerrorCodeKey, code);
            return this;
        }

        public Cinerror Build()
        {
            return new Cinerror(_message, _metadata);
        }       
    }  
}
