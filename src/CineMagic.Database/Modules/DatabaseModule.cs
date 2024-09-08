using Autofac;
using CineMagic.Database.Configurations;
using CineMagic.Database.Context;
using CineMagic.Database.Migrator;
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

            builder.Register<DatabaseMigrator>(ctx =>
            {
                var contextConfiguration = ctx.Resolve<ContextConfiguration>();
                return new DatabaseMigrator(new CineMagicDatabaseContext(contextConfiguration));
            }).As<IStartable>();
        }
    }
}
