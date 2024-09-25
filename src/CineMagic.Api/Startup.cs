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

        services.AddIdentityAuthorizaitons(_configuration);
        services.AddMassTransit(_configuration);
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
