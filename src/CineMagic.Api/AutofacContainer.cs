using Autofac;
using CineMagic.Api.Application.Modules;
using CineMagic.Common.Logging.Modules;
using CineMagic.Database.DataAccessLayer.Modules;
using CineMagic.Database.Modules;

namespace CineMagic.Api
{
    public static class AutofacContainer
    {
        public static void RegisterServices(HostBuilderContext context, ContainerBuilder containerBuilder)
        {
            containerBuilder.RegisterAssemblyModules(typeof(Program).Assembly,
            typeof(DatabaseModule).Assembly,
            typeof(DataAccessLayerModule).Assembly,
            typeof(LoggingModule).Assembly,
            typeof(ApplicationModule).Assembly);
        }
    }
}
