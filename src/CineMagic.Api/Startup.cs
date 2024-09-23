using CineMagic.Api.Application.Consumers;
using CineMagic.Api.Extensions;
using CineMagic.Models.Configurations;
using MassTransit;

namespace CineMagic.Api;

public class Startup
{
    private readonly IConfiguration _configuration;

    public Startup(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddControllers();
        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();

        services.AddMemoryCache();
        services.AddDistributedMemoryCache();

        var massTransitOptions = _configuration.GetOptions<MassTransitConfiguration>();

        services.AddMassTransit(busConfigurator =>
        {
            busConfigurator.SetKebabCaseEndpointNameFormatter();
            busConfigurator
               .AddConsumer<GenresEntityUpdatedMessageConsumer>();

            busConfigurator.UsingRabbitMq((ctx, cfg) =>
            {
                cfg.Host(massTransitOptions.Host, "/", c =>
                {
                    c.Username(massTransitOptions.Host);
                    c.Password(massTransitOptions.Password);
                });
                cfg.ConfigureEndpoints(ctx);
            });
        });
    }

    public void Configure(IApplicationBuilder app, IWebHostEnvironment env, ILogger<Startup> logger)
    {
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseExceptionsHandler();
        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        app.UseSwagger();
        app.UseSwaggerUI();
    }
}
