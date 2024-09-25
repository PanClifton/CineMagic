using CineMagic.Api.Application.Consumers;
using CineMagic.Api.Extensions;
using CineMagic.Database.Identity.Configurations;
using CineMagic.Database.Identity.Context;
using CineMagic.Database.Identity.Models;
using CineMagic.Models.Configurations;
using MassTransit;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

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

        services.AddIdentityCore<User>()
            .AddEntityFrameworkStores<IdentityContext>()
            .AddApiEndpoints();

        services.AddAuthorization();
        services.AddAuthentication(IdentityConstants.ApplicationScheme)
            .AddCookie(IdentityConstants.ApplicationScheme)
            .AddBearerToken(IdentityConstants.BearerScheme);
        var identityContextConfiguration = _configuration.GetConfiguration<IdentityContextConfiguration>();
        services.AddDbContext<IdentityContext>(options =>
        {
            options.UseMySQL(identityContextConfiguration.ConnectionString);
        });

        var massTransitOptions = _configuration.GetConfiguration<MassTransitConfiguration>();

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
        app.MapControllers().RequireAuthorization();
        app.UseExceptionsHandler();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.ApplyIdentityMigrations();     
        app.UseHttpsRedirection();
        app.AddIdentityEndpoints();
    }
}
