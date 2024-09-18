namespace CineMagic.Models.Error.Models
{
    public sealed class ApiErrorResponse
    {
        public IEnumerable<string> Errors { get; }

        internal ApiErrorResponse(IEnumerable<string> errors)
        {
            Errors = errors;
        }
    }
}
