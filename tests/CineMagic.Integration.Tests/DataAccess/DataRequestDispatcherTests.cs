using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Database.DataAccessLayer.Queries.Movie;
using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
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
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(new GetAllMoviesQuery(), CancellationToken.None);
        }


        [Fact]
        public async Task GetMovieByIdQuery()
        {
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(new GetMovieByIdQuery(Guid.Parse("B1b5ff5e-32d9-4ae3-b29a-fb3154df7393")), CancellationToken.None);
        }

        [Fact]
        public async Task CreateMovieCommand()
        {
            var movie = new MovieDto(Guid.NewGuid(), "title", "x-82", "19822", "scfi", 1);
            var command = new CreateMovieCommand(movie);
            var result = await _fixture.DataRequestDispatcher.ProcessAsync(command, CancellationToken.None);
        }

    }
}
