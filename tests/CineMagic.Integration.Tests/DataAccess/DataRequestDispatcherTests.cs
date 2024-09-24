using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent;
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
        public async Task AddUserAndMovie()
        {
            var user = new UserEntity()
            {
                FirstName = "Bartek",
                LastName = "Cybula",
                Email = Email.Create("b_c@wp.pl")
            };

            var movie = new MovieEntity()
            {
                Title = "Rambo 23",
                Description = "Some",
                Rating = 5,
                Year = "198"
            };
            await _fixture.DatabaseContext.Movies.AddAsync(movie);
            //  await _fixture.DatabaseContext.Users.AddAsync(user);
            await _fixture.DatabaseContext.SaveChangesAsync();
        }

        [Fact]
        public async Task CreateRentCommand()
        {
            var resquest = new CreateRentCommand(Guid.Parse("582d0431-73ae-4ea2-ab01-82ca05960377"), Guid.Parse("193ae3bd-4003-4b8e-b99f-93d68a78aa95"), Guid.Parse("826ecdb3-01a5-474a-aad9-76c25192c879"));

            var result = await _fixture.DataRequestDispatcher.ProcessAsync(resquest, CancellationToken.None);

        }
    }
}
