using CineMagic.Api.Application.Consumers;
using CineMagic.Common.Utils.Extensions;
using CineMagic.Models.Configurations;
using MassTransit;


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
    }
}
