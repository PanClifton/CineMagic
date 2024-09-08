using Autofac;
using CineMagic.Database.Configurations;
using Microsoft.Extensions.Configuration;

namespace CineMagic.Database.Modules
{
    public class DatabaseModule : Module
    {
        protected override void Load(ContainerBuilder builder)
        {
            builder.Register(ctx =>
            {
                var configuration = ctx.Resolve<IConfiguration>();
                var connectionString = configuration["ConfigurationKeys.AresDatabase.ConnectionString"];
                

                return new ContextConfigurattion(connectionString);
            }).SingleInstance();
        }
    }
}
