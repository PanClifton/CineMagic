using CineMagic.Database.DataAccessLayer.Queries.Movie;
using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Database.Entities;
using FluentResults;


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
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<Result, MovieEntity>(new GetAllMoviesQuery(), CancellationToken.None);
        }


        [Fact]
        public async Task GetMovieByIdQuery()
        {
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<Result, MovieEntity>(new GetMovieByIdQuery(Guid.Parse("11b5ff5e-32d9-4ae3-b29a-fb3154df7393")), CancellationToken.None);
        }

    }
}
