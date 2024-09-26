using CineMagic.Api.Application.Consumers;
using CineMagic.Common.Utils.Extensions;
using CineMagic.Database.Identity.Configurations;
using CineMagic.Database.Identity.Context;
using CineMagic.Database.Identity.Models;
using CineMagic.Models.Configurations;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Api.Extensions
{
    internal static class IServiceCollectionExtensions
    {
        internal static void AddMassTransit(this IServiceCollection services, IConfiguration configuration)
        {
            var massTransitOptions = configuration.GetConfiguration<MassTransitConfiguration>();

            services.AddMassTransit(busConfigurator =>
            {
                busConfigurator.SetKebabCaseEndpointNameFormatter();
                busConfigurator
                   .AddConsumer<GenresEntityUpdatedMessageConsumer>();

                busConfigurator.UsingRabbitMq((ctx, cfg) =>
                {
                    cfg.Host(massTransitOptions.Host, "/", c =>
                    {
                        c.Username(massTransitOptions.User);
                        c.Password(massTransitOptions.Password);
                    });
                    cfg.ConfigureEndpoints(ctx);
                });
            });
        }

        internal static void AddIdentityAuthorizaiton(this IServiceCollection services, IConfiguration configuration)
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
