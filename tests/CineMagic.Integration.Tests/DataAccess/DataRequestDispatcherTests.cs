using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Database.DataAccessLayer.Queries.Movie;
using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Models.Error.Extensions;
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
        public async Task GetAlMoviesCommad_ShouldReturn_Expected()
        {
            // act
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(new GetAllMoviesQuery(), CancellationToken.None);

            // assert
            result.Value.Should().BeEquivalentTo(_fixture.ExpectedMovies());
        }


        [Fact]
        public async Task GetMovieByIdQuery_ShouldReturn_NotFound()
        {
            // arrange
            var expectedResult = Result.Fail("Movie not found.").WithErrorCode(Models.Error.CinerrorCode.NotFound);

            // act
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(new GetMovieByIdQuery(Guid.NewGuid()), CancellationToken.None);

            // assert
            result.Should().BeEquivalentTo(expectedResult);
        }

        [Fact]
        public async Task CreateMovieCommand_And_GetMovieByIdQuery_ShouldActAsExpected()
        {
            // arrange
            var movie = _fixture.CreateMovie();            

            var command = new CreateMovieCommand(movie);

            // act
            await _fixture.DataRequestDispatcher.ProcessAsync(command, CancellationToken.None);
            var result = await _fixture.DataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(new GetMovieByIdQuery(movie.Id), CancellationToken.None);

            // assert
            result.Value.Should().BeEquivalentTo(movie);

            // cleanup
            await _fixture.RemoveMovie(movie.Id);
        }
    }
}
