using FluentResults;

namespace CineMagic.Models.Error
{
    public class Cinerror : IError
    { 
        public List<IError> Reasons { get; }

        public string Message { get; }

        public Dictionary<string, object> Metadata { get; }

        internal Cinerror(List<IError> reasons, string message, Dictionary<string, object> metadata)
        {
            Reasons = reasons;
            Message = message;
            Metadata = metadata;
        }
    }
}
