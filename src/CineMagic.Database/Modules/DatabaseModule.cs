using Autofac;
using CineMagic.Database.Configurations;
using CineMagic.Database.Context;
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
                var connectionString = configuration["database-connection-string"];

                return new ContextConfiguration(connectionString);

            }).SingleInstance();

            builder.Register(ctx =>
            {
                var contextConfiguration = ctx.Resolve<ContextConfiguration>();
                return new CineMagicDatabaseContext(contextConfiguration);
            }).InstancePerRequest();
        }
    }
}
