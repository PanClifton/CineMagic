using Microsoft.Extensions.Configuration;
using Autofac;
using CineMagic.Database.Modules;
using CineMagic.Database.Repository;
using CineMagic.Database.Entities;
using CineMagic.Database.Context;
using CineMagic.Database.UnitOfWork;

namespace CineMagic.Integration.Tests.Database
{
    public class DatabaseIntegrationTestFixture
    {
        public IRepository<MovieEntity> MovieRepository { get; }
        public CineMagicContext DatabaseContext { get; }

        public IUnitOfWork UnitOfWork { get; }

        public DatabaseIntegrationTestFixture()
        {
            var _container = CreateAutofacContainerBuilder();
            MovieRepository = _container.Resolve<IRepository<MovieEntity>>();
            DatabaseContext = _container.Resolve<CineMagicContext>();
            UnitOfWork = _container.Resolve<IUnitOfWork>();
        }

        private static IContainer CreateAutofacContainerBuilder()
        {
            var configuration = new ConfigurationBuilder()
                          .AddUserSecrets<DatabaseIntegrationTestFixture>()
                          .Build();

            var builder = new ContainerBuilder();
            builder.RegisterInstance<IConfiguration>(configuration);

            builder.RegisterModule(new DatabaseModule());
            return builder.Build();
        }
    }
}
