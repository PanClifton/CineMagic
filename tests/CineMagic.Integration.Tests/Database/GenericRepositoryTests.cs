using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Integration.Tests.Database
{
    public class GenericRepositoryTests : IClassFixture<DatabaseIntegrationTestFixture>, IAsyncLifetime
    {
        private readonly List<Guid> _movieIdsToDelete = new();
        private readonly DatabaseIntegrationTestFixture _fixture;

        public GenericRepositoryTests(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task InsertAsync_WhenCalled_ShouldInsertAsync()
        {
            // arrange
            var dummyMovie = DummyMovieEntity;
            _movieIdsToDelete.Add(dummyMovie.Id);

            // act
            await _fixture.UnitOfWork.BeginTransactionAsync(CancellationToken.None);

            await _fixture.MovieRepository.InsertAsync(dummyMovie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            await _fixture.UnitOfWork.CommitTransactionAsync(CancellationToken.None);

            // assert
            var movieFromDatabase = await _fixture.DatabaseContext.Movies.FirstOrDefaultAsync(x => x.Id == dummyMovie.Id, CancellationToken.None);

            movieFromDatabase.Should().BeEquivalentTo(dummyMovie, options => options.Excluding(p => p.CreatedAt));
            movieFromDatabase?.CreatedAt.Should().NotBe(default);
        }

        [Fact]
        public async Task Update_WhenCalled_ShouldUpdate()
        {
            var movie = await _fixture.MovieRepository.GetByIdAsync(Guid.Parse("71e85393-e087-4b5f-aa25-80b6a8919fd5"), CancellationToken.None);

            movie.Rating = 2;

            _fixture.MovieRepository.Update(movie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);
        }

        public Task InitializeAsync()
        {
            return Task.CompletedTask;
        }

        public async Task DisposeAsync()
        {
            await CleanUpDatabase();
        }

        private static MovieEntity DummyMovieEntity => new MovieEntity()
        {
            Id = Guid.NewGuid(),
            Title = "Batman Returns",
            Genre = "Action",
            Description = "v",
            Year = "1992",
            Rating = 4
        };

        private async Task CleanUpDatabase()
        {
            foreach (var movieId in _movieIdsToDelete)
            {
                var movie = await _fixture.DatabaseContext.Movies.FindAsync(movieId);
                if (movie is null)
                {
                    continue;
                }

                _fixture.DatabaseContext.Movies.Remove(movie);
                await _fixture.DatabaseContext.SaveChangesAsync();
            }
        }
    }
}
