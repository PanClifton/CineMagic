using CineMagic.Common.Utils.Extensions;
using CineMagic.Database.Auth.Configurations;
using CineMagic.Database.Auth.Context;
using CineMagic.Database.Auth.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CineMagic.Database.Auth.Extensions
{
    public static class WebApplicationBuilderExtensions
    {
        public static void AddIdentityAuthorizaiton(this WebApplicationBuilder builder)
        {
            builder.Services.AddIdentityCore<AuthUser>()
                .AddEntityFrameworkStores<IdentityContext>()
                .AddApiEndpoints();

            builder.Services.AddAuthorization();
            builder.Services.AddAuthentication(IdentityConstants.ApplicationScheme)
                .AddCookie(IdentityConstants.ApplicationScheme)
                .AddBearerToken(IdentityConstants.BearerScheme);

            var identityContextConfiguration = builder.Configuration.GetConfiguration<IdentityContextConfiguration>();
            builder.Services.AddDbContext<IdentityContext>(options =>
            {
                options.UseMySQL(identityContextConfiguration.ConnectionString);
            });
        }
    }
}
