using Autofac;
using CineMagic.Database.Modules;
using Microsoft.EntityFrameworkCore.Scaffolding.Metadata;

namespace CineMagic.Api
{
    public static class AutofacContainer
    {
        public static void RegisterServices(HostBuilderContext context, ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterAssemblyModules(typeof(Program).Assembly,
                typeof(DatabaseModule).Assembly);
        }
    }
}
