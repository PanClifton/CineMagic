using CineMagic.Api.Application.Consumers;
using CineMagic.Api.Extensions;
using CineMagic.Database.Identity.Context;
using CineMagic.Database.Identity.Models;
using CineMagic.Models.Configurations;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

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

        services.AddAuthorization();
        services.AddAuthentication().AddCookie(IdentityConstants.ApplicationScheme);

        services.AddIdentityCore<User>()
            .AddEntityFrameworkStores<IdentityContext>() // 3:35
            .AddApiEndpoints();

        services.AddDbContext<IdentityContext>(options =>
        {
            options.UseMySQL("server=localhost;port=3307;user=root;password=password;database=identity_database");
        });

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
                    c.Username(massTransitOptions.User);
                    c.Password(massTransitOptions.Password);
                });
                cfg.ConfigureEndpoints(ctx);
            });
        });
    }

    public void Configure(WebApplication app, IWebHostEnvironment env)
    {
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseExceptionsHandler();
        app.UseEndpoints(endpoints => { endpoints.MapControllers(); });
        app.UseSwagger();
        app.UseSwaggerUI();

        app.ApplyIdentityMigrations();
        app.MapIdentityApi<User>();

    }
}
