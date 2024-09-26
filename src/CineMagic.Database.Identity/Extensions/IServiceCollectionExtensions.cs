using CineMagic.Database.Identity.Configurations;
using CineMagic.Database.Identity.Context;
using CineMagic.Database.Identity.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CineMagic.Common.Utils.Extensions;

namespace CineMagic.Database.Identity.Extensions
{
    public static class IServiceCollectionExtensions
    {
        public static void AddIdentityAuthorizaiton(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddIdentityCore<User>()
                .AddEntityFrameworkStores<IdentityContext>()
                .AddApiEndpoints();

            services.AddAuthorization();
            services.AddAuthentication(IdentityConstants.ApplicationScheme)
                .AddCookie(IdentityConstants.ApplicationScheme)
                .AddBearerToken(IdentityConstants.BearerScheme);

            var identityContextConfiguration = configuration.GetConfiguration<IdentityContextConfiguration>();
            services.AddDbContext<IdentityContext>(options =>
            {
                options.UseMySQL(identityContextConfiguration.ConnectionString);
            });
        }
    }
}
