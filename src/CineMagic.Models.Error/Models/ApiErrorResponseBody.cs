namespace CineMagic.Models.Error.Models
{
    public sealed class ApiErrorResponseBody
    {
        public IEnumerable<string> Errors { get; }

        private ApiErrorResponseBody(IEnumerable<string> errors)
        {
            Errors = errors;
        }

        public static ApiErrorResponseBody Create(params string[] errors)
        {
            return new ApiErrorResponseBody(errors);
        }
    }
}
