namespace CineMagic.Models.Error.Models
{
    public sealed class ApiErrorResponseBody
    {
        public IEnumerable<string> Errors { get; }

        internal ApiErrorResponseBody(IEnumerable<string> errors)
        {
            Errors = errors;
        }
    }
}
