using Autofac;
using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using static Org.BouncyCastle.Crypto.Engines.SM2Engine;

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
        public async Task TestUpf()
        {
            var movie = await _fixture.MovieRepository.GetByIdAsync(Guid.Parse("0743a8cb-b94a-4d41-a847-e1d49db403d7"), CancellationToken.None);


            _fixture.MovieRepository.Update(movie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);
        }


    }
}
