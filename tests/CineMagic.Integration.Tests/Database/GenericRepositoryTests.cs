using CineMagic.Common.StrongTypes;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Integration.Tests.Database
{
    [Collection(nameof(DatabaseCollection))]
    public class GenericRepositoryTests
    {
        private readonly DatabaseIntegrationTestFixture _fixture;

        public GenericRepositoryTests(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task InsertAsync_WhenCalled_ShouldInsertAsync()
        {
            // arrange
            var dummyMovie = _fixture.CreateDummyMovieEntity(movieId: Guid.NewGuid());

            // act
            await _fixture.UnitOfWork.BeginTransactionAsync(CancellationToken.None);

            await _fixture.MovieRepository.AddAsync(dummyMovie, CancellationToken.None);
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
            var movieToUpdate = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _fixture.BatmanId, CancellationToken.None);

            // act 
            movieToUpdate.Title = titleToUpdate;

            _fixture.MovieRepository.Update(movieToUpdate);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            // assert
            var updatedMovie = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _fixture.BatmanId, CancellationToken.None);

            updatedMovie.Title.Should().Be(titleToUpdate);
        }

        [Fact]
        public async Task Remove_WhenCalled_ShouldRemove()
        {
            // arrange
            var movieToDelete = await _fixture.DatabaseContext.Movies.FirstAsync(x => x.Id == _fixture.RoomId);

            // act
            await _fixture.MovieRepository.RemoveAsync(movieToDelete.Id);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            // assert 
            var deletedMovie = await _fixture.DatabaseContext.Movies.FirstOrDefaultAsync(x => x.Id == _fixture.RoomId);
            deletedMovie.Should().BeNull();
        }

        [Fact]
        public async Task GetByIdAsync_WhenCalled_ShouldGetByIdAsync()
        {
            // arrange
            var expectedMovie = _fixture.CreateDummyMovieEntity(_fixture.FirstBloodId, "First Blood");

            // act
            var movie = await _fixture.MovieRepository.FirstOrDefaultAsync(_fixture.FirstBloodId, CancellationToken.None);

            // assert 
            movie.Should().BeEquivalentTo(expectedMovie, options => options.Excluding(p => p.CreatedAt).Excluding(p => p.LastUpdatedAt));
        }

        [Fact]
        public async Task GetByAsync_WhenCalled_ShouldGetByAsync()
        {
            // arrange
            var expectedMovies = new List<MovieEntity> { _fixture.CreateDummyMovieEntity(_fixture.FirstBloodId, "First Blood") };

            // act
            var movie = await _fixture.MovieRepository.Where(x => x.Id == _fixture.FirstBloodId).ToListAsync();

            // assert 
            movie.Should().BeEquivalentTo(expectedMovies, options => options.Excluding(p => p.CreatedAt).Excluding(p => p.LastUpdatedAt));
        }

        [Fact]
        public async Task User_ShouldBe_Added()
        {
            var user = new UserEntity()
            {
                Email = Email.Create("asd@wp.com"),
                FirstName = "Test",
                LastName = "Test",
            };

            var users = await _fixture.DatabaseContext.Users.ToListAsync();

            await _fixture.DatabaseContext.Users.AddAsync(user);
            await _fixture.DatabaseContext.SaveChangesAsync();

            await _fixture.DatabaseContext.Users.Where(x => x.Email.Value == user.Email.Value).ExecuteDeleteAsync();
        }
    }
}
