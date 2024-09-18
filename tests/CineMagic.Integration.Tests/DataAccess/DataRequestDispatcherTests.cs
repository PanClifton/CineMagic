using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Database.DataAccessLayer.Queries.Movie;
using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Models.Error.Extensions;
using FluentResults;

namespace CineMagic.Integration.Tests.DataAccess
{
    [Collection(nameof(DatabaseCollection))]
    public class DataRequestDispatcherTests
    {
        private readonly DatabaseIntegrationTestFixture _fixture;

        public DataRequestDispatcherTests(DatabaseIntegrationTestFixture fixture)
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

        [Fact]
        public async Task MovieAddGenresCommand_Test()
        {
            var command = new MovieAddGenresCommand(Guid.Parse("d2e67f44-bf01-4ed8-b24d-dde4e4575ca3"), [Guid.Parse("bf616d8f-7598-11ef-9a0f-0242ac120002"), Guid.Parse("bf6363b3-7598-11ef-9a0f-0242ac120002")]);

            var result = await _fixture.DataRequestDispatcher.ProcessAsync(command, CancellationToken.None);
        }
    }
}
