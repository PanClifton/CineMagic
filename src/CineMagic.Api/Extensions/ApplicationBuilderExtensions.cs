using CineMagic.Database.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;

namespace CineMagic.Api.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder PrepareDatabase(this IApplicationBuilder appBuilder)
        {
            using var serviceScope = appBuilder.ApplicationServices
             .GetService<IServiceScopeFactory>()
             ?.CreateScope();

            if (serviceScope is not null)
            {
                var dbContext = serviceScope
                   .ServiceProvider
                   .GetRequiredService<CineMagicDatabaseContext>();
              

                dbContext.Database.Migrate();
            }

            return appBuilder;
        }
    }
}
