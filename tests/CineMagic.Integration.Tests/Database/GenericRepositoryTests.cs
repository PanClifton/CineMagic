using Autofac;
using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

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
                Title = "tototo",
                Genre = "test",
                Description = "description",
                Year = "1983",
                Rating = 4
            };

            await _fixture.MovieRepository.InsertAsync(movie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);


        }

        [Fact]
        public async Task Get()
        {
            var movies = await _fixture.MovieRepository.GetByAsync(x => x.Title == "tototo", CancellationToken.None).ToListAsync();

          
        }
    }
}
