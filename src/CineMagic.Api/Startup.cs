using CineMagic.Api.Application.Consumers;
using CineMagic.Api.Extensions;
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
            .AddCookie(IdentityConstants.ApplicationScheme);
            //.AddBearerToken(IdentityConstants.BearerScheme);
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
        app.MapControllers().RequireAuthorization();
        app.UseExceptionsHandler();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.ApplyIdentityMigrations();
        app.UseCookiePolicy();
        app.UseHttpsRedirection();

        app.MapGroup("identity").MapIdentityApi<User>();

        app.MapGet("users/me", async (ClaimsPrincipal claims, IdentityContext context) =>
        {
            string userId = claims.Claims.First(c => c.Type == ClaimTypes.NameIdentifier).Value;

            return await context.Users.FindAsync(userId);
        }).RequireAuthorization();

        app.MapPost("/api/logout", async (SignInManager<User> signInManager) =>
        {
            await signInManager.SignOutAsync(); // Sign out the user
            return Results.Ok(new { message = "Logged out successfully" });
        });
    }
}
