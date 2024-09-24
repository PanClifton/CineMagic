using Autofac;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using CineMagic.Api;
using Autofac.Extensions.DependencyInjection;
using CineMagic.Common.Logging.Formatters;
using Google.Protobuf.Reflection;
using System;
using Microsoft.Extensions.Logging.Console;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = CreateHostBuilder(args);
        builder.Build().Run();
    }

    public static IHostBuilder CreateHostBuilder(string[] args) =>
        Host.CreateDefaultBuilder(args)
        .UseServiceProviderFactory(new AutofacServiceProviderFactory())
         .ConfigureLogging(loggerBuilder =>
         {
             loggerBuilder
                 .ClearProviders()
                 .AddConsole(configure => configure.FormatterName = nameof(ConsoleLogFormatter))
                 .AddConsoleFormatter<ConsoleLogFormatter, ConsoleFormatterOptions>();

         })
        .ConfigureAppConfiguration((ctx, configBuilder) =>
        {
            configBuilder.SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", false)
            .AddJsonFile($"appsettings.{ctx.HostingEnvironment.EnvironmentName}.json", optional: false);

            if (ctx.HostingEnvironment.IsDevelopment())
            {
                configBuilder.AddUserSecrets<Program>();
            }
        })
        .ConfigureWebHostDefaults(webBuilder =>
        {
            webBuilder.UseStartup<Startup>();
        }).ConfigureContainer<ContainerBuilder>(AutofacContainer.RegisterServices);
}