using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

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
            var dummyMovie = CreateDummyMovieEntity(movieId: Guid.NewGuid());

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
            // arrange
            var titleToUpdate = "Dark Knight";
            var movieToUpdate = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _batmanId, CancellationToken.None);

            // act 
            movieToUpdate.Title = titleToUpdate;

            _fixture.MovieRepository.Update(movieToUpdate);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            // assert
            var updatedMovie = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _batmanId, CancellationToken.None);

            updatedMovie.Title.Should().Be(titleToUpdate);
        }

        [Fact]
        public async Task Remove_WhenCalled_ShouldRemove()
        {
            // arrange
            var movieToDelete = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _roomId);

            // act
            _fixture.MovieRepository.Remove(movieToDelete);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            // assert 
            var deletedMovie = await _fixture.DatabaseContext.Movies.FirstOrDefaultAsync(x => x.Id == _roomId);
            deletedMovie.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_WhenCalled_ShouldGetByIdAsync()
        {
            // arrange
            var expectedMovie = CreateDummyMovieEntity(_firstBloodId, "First Blood");

            // act
            var movie = await _fixture.MovieRepository.GetByIdAsync(_firstBloodId, CancellationToken.None);

            // assert 
            movie.Should().BeEquivalentTo(expectedMovie, options => options.Excluding(p => p.CreatedAt).Excluding(p => p.LastUpdatedAt));
        }

        [Fact]
        public async Task GetByAsync_WhenCalled_ShouldGetByAsync()
        {
            // arrange
            var expectedMovies = new List<MovieEntity> { CreateDummyMovieEntity(_firstBloodId, "First Blood") };

            // act
            var movie = await _fixture.MovieRepository.GetByAsync(x => x.Id == _firstBloodId, CancellationToken.None).ToListAsync();

            // assert 
            movie.Should().BeEquivalentTo(expectedMovies, options => options.Excluding(p => p.CreatedAt).Excluding(p => p.LastUpdatedAt));
        }

        public async Task InitializeAsync()
        {
            await PrepareDatabaseAsync();
        }

        public async Task DisposeAsync()
        {
            await CleanUpDatabaseAsync();
        }

        private MovieEntity CreateDummyMovieEntity(Guid movieId, string title = "Batman Returns", string genre = "Action")
        {
            var movie = new MovieEntity()
            {
                Id = movieId,
                Title = title,
                Genre = genre,
                Description = "some description",
                Year = "1992",
                Rating = 4
            };
            _movieIdsToDelete.Add(movie.Id);
            return movie;
        }

        private async Task CleanUpDatabaseAsync()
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

        private async Task PrepareDatabaseAsync()
        {
            var rambo = CreateDummyMovieEntity(movieId: _firstBloodId, title: "First Blood");
            var animatrix = CreateDummyMovieEntity(movieId: _animatrixId, title: "Animatrix");
            var batman = CreateDummyMovieEntity(movieId: _batmanId);
            var room = CreateDummyMovieEntity(movieId: _roomId, title: "The Room");

            await _fixture.DatabaseContext.Movies.AddRangeAsync(rambo, animatrix, batman, room);
            await _fixture.DatabaseContext.SaveChangesAsync();
        }

        private Guid _batmanId = Guid.NewGuid();
        private Guid _firstBloodId = Guid.NewGuid();
        private Guid _animatrixId = Guid.NewGuid();
        private Guid _roomId = Guid.NewGuid();
    }
}
