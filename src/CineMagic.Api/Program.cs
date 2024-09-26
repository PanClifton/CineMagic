using Autofac;
using CineMagic.Api;
using Autofac.Extensions.DependencyInjection;
using CineMagic.Database.Auth.Extensions;
using CineMagic.Api.Extensions;

public class Program
{
    public static void Main(string[] args)
    {
        WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

        builder.Host.UseServiceProviderFactory(new AutofacServiceProviderFactory());

        builder.Configuration
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
         
        if (builder.Environment.IsDevelopment())
        {
            builder.Configuration.AddUserSecrets<Program>();
        }

        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddMemoryCache();
        builder.Services.AddDistributedMemoryCache();

        builder.AddIdentityAuthorizaiton();

        builder.Services.AddMassTransit(builder.Configuration);

        builder.Host.ConfigureContainer<ContainerBuilder>(AutofacContainer.RegisterServices);  
                
        var app = builder.Build();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers().RequireAuthorization();
        app.UseExceptionsHandler();
        app.UseSwagger();
        app.UseSwaggerUI();
        app.UseHttpsRedirection();
        app.AddIdentityEndpoints();
        app.Run();
    }
}