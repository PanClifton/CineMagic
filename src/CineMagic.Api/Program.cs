using Autofac;
using CineMagic.Api;
using Autofac.Extensions.DependencyInjection;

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
        
        builder.Host.ConfigureContainer<ContainerBuilder>(AutofacContainer.RegisterServices);
        var startup = new Startup(builder.Configuration);
        startup.ConfigureServices(builder.Services);
                
        var app = builder.Build();       
        startup.Configure(app, app.Environment);                
        app.Run();
    }

}