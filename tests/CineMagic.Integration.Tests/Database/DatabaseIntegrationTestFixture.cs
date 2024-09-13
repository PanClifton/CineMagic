using Microsoft.Extensions.Configuration;
using Autofac;
using CineMagic.Database.Modules;
using CineMagic.Database.Repository;
using CineMagic.Database.Entities;
using CineMagic.Database.Context;
using CineMagic.Database.UnitOfWork;

namespace CineMagic.Integration.Tests.Database
{
    public class DatabaseIntegrationTestFixture : IAsyncLifetime
    {
        private readonly List<Guid> _movieIdsToDelete = new();

        public IRepository<MovieEntity> MovieRepository { get; }
        public CineMagicContext DatabaseContext { get; }

        public IUnitOfWork UnitOfWork { get; }

        public DatabaseIntegrationTestFixture()
        {
            var _container = CreateAutofacContainerBuilder();
            MovieRepository = _container.Resolve<IRepository<MovieEntity>>();
            DatabaseContext = _container.Resolve<CineMagicContext>();
            UnitOfWork = _container.Resolve<IUnitOfWork>();
        }

        private static IContainer CreateAutofacContainerBuilder()
        {
            var configuration = new ConfigurationBuilder()
                          .AddUserSecrets<DatabaseIntegrationTestFixture>()
                          .Build();

            var builder = new ContainerBuilder();
            builder.RegisterInstance<IConfiguration>(configuration);

            builder.RegisterModule(new DatabaseModule());
            return builder.Build();
        }

        public async Task InitializeAsync()
        {
            await PrepareDatabaseAsync();
        }

        public async Task DisposeAsync()
        {
            await CleanUpDatabaseAsync();
        }

        public MovieEntity CreateDummyMovieEntity(Guid movieId, string title = "Batman Returns", string genre = "Action")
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
                var movie = await DatabaseContext.Movies.FindAsync(movieId);
                if (movie is null)
                {
                    continue;
                }

                DatabaseContext.Movies.Remove(movie);
                await DatabaseContext.SaveChangesAsync();
            }
        }

        private async Task PrepareDatabaseAsync()
        {
            var rambo = CreateDummyMovieEntity(movieId: FirstBloodId, title: "First Blood");
            var animatrix = CreateDummyMovieEntity(movieId: AnimatrixId, title: "Animatrix");
            var batman = CreateDummyMovieEntity(movieId: BatmanId);
            var room = CreateDummyMovieEntity(movieId: RoomId, title: "The Room");

            await DatabaseContext.Movies.AddRangeAsync(rambo, animatrix, batman, room);
            await DatabaseContext.SaveChangesAsync();
        }

        public Guid BatmanId = Guid.NewGuid();
        public Guid FirstBloodId = Guid.NewGuid();
        public Guid AnimatrixId = Guid.NewGuid();
        public Guid RoomId = Guid.NewGuid();
    }
}
