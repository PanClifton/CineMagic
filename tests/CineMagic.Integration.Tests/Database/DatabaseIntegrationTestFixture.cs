using Microsoft.Extensions.Configuration;
using Autofac;
using CineMagic.Database.Modules;

namespace CineMagic.Integration.Tests.Database
{
    public class DatabaseIntegrationTestFixture
    {
        public IContainer Container { get; }

        public DatabaseIntegrationTestFixture()
        {
            Container = CreateAutofacContainerBuilder();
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

        public override bool Equals(object? obj)
        {
            return obj is DatabaseIntegrationTestFixture fixture;
        }
    }
}
