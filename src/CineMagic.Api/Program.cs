using Autofac;
using CineMagic.Api;
using Autofac.Extensions.DependencyInjection;
using CineMagic.Database.Auth.Extensions;
using CineMagic.Api.Extensions;
using Microsoft.AspNetCore.Mvc;
using CineMagic.Models.Error.Models;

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

        builder.Services.AddControllers().ConfigureCineMagicApiBehaviorOptions(); 
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddMemoryCache();
        builder.Services.AddDistributedMemoryCache();

        builder.AddIdentityAuthorizaiton();
        builder.AddMassTransit();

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