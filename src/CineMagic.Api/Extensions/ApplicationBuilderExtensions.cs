using CineMagic.Models.Error.Models;
using Newtonsoft.Json;
using System.Net;
using System.Net.Mime;

namespace CineMagic.Api.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static void UseExceptionsHandler(this IApplicationBuilder appBuilder)
        {
            appBuilder.UseExceptionHandler(error =>
            {
                error.Run(async context =>
                {
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    context.Response.ContentType = MediaTypeNames.Application.Json;
                    var error = ApiErrorResponseBody.Create("Unhandled exception was thrown. Please see logs for more details.");
                    await context.Response.WriteAsync(JsonConvert.SerializeObject(error));
                });
            });
        }
    }
}
