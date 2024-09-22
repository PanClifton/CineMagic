using Autofac;
using CineMagic.Database.Configurations;
using CineMagic.Database.Context;
using CineMagic.Database.Interceptors;
using CineMagic.Database.Migrator;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using Microsoft.EntityFrameworkCore.Diagnostics;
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
                var rootConnectionString = configuration["Database:ConnectionStrings:root-user"];
                var readWriteConnectionString = configuration["Database:ConnectionStrings:read-write-user"];

                return new ContextConfiguration(rootConnectionString, readWriteConnectionString);

            }).SingleInstance();

            builder
                .RegisterType<CineMagicContext>().InstancePerLifetimeScope();

            builder
                .RegisterType<SaveChangesOnTimestampInterceptor>()
                .As<IInterceptor>();
            builder
              .RegisterType<SaveChangesOnCachableInterceptor>()
              .As<IInterceptor>();
     
            builder
                .RegisterGeneric(typeof(Repository<>))
                .As(typeof(IRepository<>));

            builder
                .RegisterType<DatabaseMigrator>()
                .As<IStartable>();

            builder
                .RegisterType<UnitOfWork.UnitOfWork>()
                .As<IUnitOfWork>();

            builder
                .RegisterType<CineMagicScaffoldContext>()
                .AsSelf().InstancePerLifetimeScope();
        }
    }
}
