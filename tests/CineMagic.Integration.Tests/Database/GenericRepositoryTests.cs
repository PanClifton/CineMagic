using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Integration.Tests.Database
{
    public class GenericRepositoryTests : IClassFixture<DatabaseIntegrationTestFixture>, IAsyncLifetime
    {
        private readonly DatabaseIntegrationTestFixture _fixture;

        public GenericRepositoryTests(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task InsertAsync_WhenCalled_ShouldInsertAsync()
        {
            // act
            await _fixture.UnitOfWork.BeginTransactionAsync(CancellationToken.None);

            await _fixture.MovieRepository.InsertAsync(DummyMovieEntity, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);

            await _fixture.UnitOfWork.CommitTransactionAsync(CancellationToken.None);

            // assert
            var movieFromDatabase = await _fixture.DatabaseContext.Movies.FirstOrDefaultAsync(x => x.Id == DummyMovieEntity.Id, CancellationToken.None);

            movieFromDatabase.Should().BeEquivalentTo(DummyMovieEntity, options => options.Excluding(p => p.CreatedAt));
            movieFromDatabase?.CreatedAt.Should().NotBe(default);
        }

        [Fact]
        public async Task TestUpf()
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
            var movie = _fixture.DatabaseContext.Movies.Find(DummyMovieEntity.Id);
            _fixture.DatabaseContext.Movies.Remove(movie);
            await _fixture.DatabaseContext.SaveChangesAsync();
        }

        private static MovieEntity DummyMovieEntity = new MovieEntity()
        {
            Id = Guid.Parse("80644d47-f435-4d3a-8220-8ab9d0ba51df"),
            Title = "Batman Returns",
            Genre = "Action",
            Description = "v",
            Year = "1992",
            Rating = 4
        };
    }
}
