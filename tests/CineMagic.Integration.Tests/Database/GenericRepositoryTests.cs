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
                Title = "ddd",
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
            var movie = await _fixture.MovieRepository.GetByIdAsync(Guid.Parse("cbbc11e1-f136-44d1-8766-5efaf9796e80"), CancellationToken.None);

            movie.Rating = 66666;

            _fixture.MovieRepository.Update(movie, CancellationToken.None);
            await _fixture.UnitOfWork.SaveChangesAsync(CancellationToken.None);
        }


    }
}
