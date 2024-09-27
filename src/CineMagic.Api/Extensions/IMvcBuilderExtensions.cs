using CineMagic.Models.Error.Models;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Extensions
{
    internal static class IMvcBuilderExtensions
    {
        internal static void ConfigureCineMagicApiBehaviorOptions(this IMvcBuilder builder)
        {
            builder.ConfigureApiBehaviorOptions(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(m => m.Value?.Errors.Count > 0)
                        .SelectMany(m => m.Value?.Errors.Select(e => e.ErrorMessage))
                        .ToArray();

                    return new BadRequestObjectResult(ApiErrorResponseBody.Create(errors));
                };
            });
        }
    }
}
