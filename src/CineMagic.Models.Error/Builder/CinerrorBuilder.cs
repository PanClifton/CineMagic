namespace CineMagic.Models.Error.Builder
{
    public class CinerrorBuilder : ICinerrorBuilder, IWithMetadataBuilder
    {
        private string _message = string.Empty;

        public Dictionary<string, object> _metadata = new();

        public IWithMetadataBuilder WithErrorMessage(string message)
        {
            _message = message;
           return this;
        }

        public IWithMetadataBuilder WithMatdata(string key, object metadata)
        {
            _metadata.Add(key, metadata);
            return this;
        }

        public Cinerror Build()
        {
            return new Cinerror(_message, _metadata);
        }
    }
  
}
