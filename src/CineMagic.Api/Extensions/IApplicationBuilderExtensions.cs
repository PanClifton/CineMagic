using CineMagic.Database.Identity.Context;
using Microsoft.EntityFrameworkCore;
using System.Net;
using CineMagic.Models.Error.Models;
using Newtonsoft.Json;
using System.Net.Mime;

namespace CineMagic.Api.Extensions
{
    internal static class IApplicationBuilderExtensions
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

        internal static void ApplyIdentityMigrations(this IApplicationBuilder appBuilder)
        {
            using var scope = appBuilder.ApplicationServices.CreateScope();
            using var conext = scope.ServiceProvider.GetRequiredService<IdentityContext>();

            conext.Database.Migrate();
        }  
    }
}
