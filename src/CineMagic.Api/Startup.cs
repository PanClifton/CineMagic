using CineMagic.Api.Extensions;
using CineMagic.Database.Identity.Extensions;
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

        services.AddIdentityAuthorizaiton(_configuration);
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
