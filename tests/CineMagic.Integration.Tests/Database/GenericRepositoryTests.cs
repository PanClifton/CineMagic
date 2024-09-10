using Autofac;
using CineMagic.Database.Context;

namespace CineMagic.Integration.Tests.Database
{
    public class GenericRepositoryTests : IClassFixture<DatabaseIntegrationTestFixture>
    {
        private readonly DatabaseIntegrationTestFixture _fixture;
        public GenericRepositoryTests(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public void Test()
        {
            var context = _fixture.Container.Resolve<CineMagicScaffoldContext>();
        }
    }
}
