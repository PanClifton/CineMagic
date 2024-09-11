
using CineMagic.Database.DataAccessLayer.Queries.Movie;
using CineMagic.Integration.Tests.Database;
using static Google.Protobuf.Compiler.CodeGeneratorResponse.Types;

namespace CineMagic.Integration.Tests.DataAccess
{
    public class DataRequestDispatcherTests : IClassFixture<DataAccessIntegrationTestFixture>
    {
        private readonly DataAccessIntegrationTestFixture _fixture;

        public DataRequestDispatcherTests(DataAccessIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GetAlMoviesCommad()
        {
            var result = await _fixture.DataRequestDispatcher.ProcessAsync(new GetAllMoviesQuery(), CancellationToken.None);
        }

    }
}
