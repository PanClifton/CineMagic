using Autofac;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Modules;
using CineMagic.Database.Entities;
using CineMagic.Database.Modules;
using CineMagic.Database.Repository;
using CineMagic.Integration.Tests.Database;
using Microsoft.Extensions.Configuration;


namespace CineMagic.Integration.Tests.DataAccess
{
    public class DataAccessIntegrationTestFixture
    {
        public IDataRequestDispatcher DataRequestDispatcher { get; }
        public DataAccessIntegrationTestFixture()
        {
            var _container = CreateAutofacContainerBuilder();

            DataRequestDispatcher = _container.Resolve<IDataRequestDispatcher>();
        }

        private static IContainer CreateAutofacContainerBuilder()
        {
            var configuration = new ConfigurationBuilder()
                          .AddUserSecrets<DatabaseIntegrationTestFixture>()
                          .Build();

            var builder = new ContainerBuilder();
            builder.RegisterInstance<IConfiguration>(configuration);

            builder.RegisterModule(new DatabaseModule());
            builder.RegisterModule(new DataAccessLayerModule());
            return builder.Build();
        }
    }
}
