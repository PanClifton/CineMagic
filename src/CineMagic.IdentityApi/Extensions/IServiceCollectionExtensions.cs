using CineMagic.Database.Identity.Context;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.IdentityApi.Extensions
{
    internal static class IServiceCollectionExtensions
    {
        internal static void ApplyIdentityMigrations(this IApplicationBuilder appBuilder)
        {
            using var scope = appBuilder.ApplicationServices.CreateScope();
            using var conext = scope.ServiceProvider.GetRequiredService<IdentityContext>();

            conext.Database.Migrate();
        }
    }
}
