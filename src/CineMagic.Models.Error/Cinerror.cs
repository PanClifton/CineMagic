using FluentResults;

namespace CineMagic.Models.Error
{
    public class Cinerror : IError
    {
        public static readonly string CinerrorCodeKey = nameof(CinerrorCodeKey);

        public List<IError> Reasons { get; }

        public string Message { get; }

        public Dictionary<string, object> Metadata { get; }

        internal Cinerror(string message, Dictionary<string, object> metadata)
        {
            Reasons = new List<IError>();
            Message = message;
            Metadata = metadata;
        }
    }
}
