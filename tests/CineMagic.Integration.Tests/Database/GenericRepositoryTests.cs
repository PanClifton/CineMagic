using CineMagic.Database.Entities;

namespace CineMagic.Integration.Tests.Database
{
    public class GenericRepositoryTests : IClassFixture<DatabaseIntegrationTestFixture>
    {
        private readonly DatabaseIntegrationTestFixture _fixture;
        public GenericRepositoryTests(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Test()
        {
            var movie = new MovieEntity()
            {
                Title = "sssss",
                Genre = "test",
                Description = "v",
                Year = "1983",
                Rating = 4
            };

            await _fixture.UnitOfWork.BeginTransactionAsync(CancellationToken.None);
            await _fixture.MovieRepository.InsertAsync(movie, CancellationToken.None);

            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);
            await _fixture.UnitOfWork.CommitTransactionAsync(CancellationToken.None);
        }


        [Fact]
        public async Task TestUpf()
        {
            var movie = await _fixture.MovieRepository.GetByIdAsync(Guid.Parse("49d40ee4-7fe1-4174-8bf7-bdec5c041eca"), CancellationToken.None);

            movie.Rating = 66666;

            _fixture.MovieRepository.Update(movie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);
        }


    }
}
