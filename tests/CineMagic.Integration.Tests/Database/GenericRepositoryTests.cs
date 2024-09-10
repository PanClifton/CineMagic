using Autofac;
using CineMagic.Database.Context;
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
                Title = "title",
                Genre = "test",
                Description = "description",
                Year = "1983"
            };

            //await _fixture.MovieRepository.InsertAsync(movie, CancellationToken.None);
            await _fixture.DatabaseContext.Movies.AddAsync(movie, CancellationToken.None);
            await _fixture.DatabaseContext.SaveChangesAsync();
        }
    }
}
