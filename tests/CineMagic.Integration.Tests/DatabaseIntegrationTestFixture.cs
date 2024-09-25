using Microsoft.Extensions.Configuration;
using Autofac;
using CineMagic.Database.Modules;
using CineMagic.Database.Repository;
using CineMagic.Database.Entities;
using CineMagic.Database.Context;
using CineMagic.Database.UnitOfWork;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Database.DataAccessLayer.Modules;
using Microsoft.Extensions.Logging;
using MassTransit.RabbitMqTransport;
using MassTransit;
using CineMagic.Database.Interceptors;

namespace CineMagic.Integration.Tests
{
    public class DatabaseIntegrationTestFixture : IAsyncLifetime
    {
        private readonly List<Guid> _movieIdsToDelete = new();

        public IRepository<MovieEntity> MovieRepository { get; }
        public CineMagicContext DatabaseContext { get; }

        public IUnitOfWork UnitOfWork { get; }
        public IDataRequestDispatcher DataRequestDispatcher { get; }

        public DatabaseIntegrationTestFixture()
        {
            var _container = CreateAutofacContainerBuilder();
            MovieRepository = _container.Resolve<IRepository<MovieEntity>>();
            DatabaseContext = _container.Resolve<CineMagicContext>();
            UnitOfWork = _container.Resolve<IUnitOfWork>();
            DataRequestDispatcher = _container.Resolve<IDataRequestDispatcher>();
        }

        private static IContainer CreateAutofacContainerBuilder()
        {
            var configuration = new ConfigurationBuilder()
                          .AddUserSecrets<DatabaseIntegrationTestFixture>()
                          .Build();

            var builder = new ContainerBuilder();

            builder.RegisterInstance<IConfiguration>(configuration);

            builder.RegisterInstance(Mock.Of<ILogger<UnitOfWork>>());
            builder.RegisterInstance(Mock.Of<ILogger<SaveChangesOnTimestampInterceptor>>());
            builder.RegisterInstance(Mock.Of<IPublishEndpoint>());

            builder.RegisterModule(new DatabaseModule());
            builder.RegisterModule(new DataAccessLayerModule());
            return builder.Build();
        }

        public MovieEntity CreateDummyMovieEntity(Guid movieId, string title = "Batman Returns")
        {
            var movie = new MovieEntity()
            {
                Id = movieId,
                Title = title,
                Description = "some description",
                Year = "1992",
                Rating = 4
            };
            _movieIdsToDelete.Add(movie.Id);
            return movie;
        }

        public MovieDto CreateMovie()
        {
            var movie = new MovieDto(Guid.NewGuid(), "Terminator", "description", "1980", 5);
            _movieIdsToDelete.Add(movie.Id);

            return movie;
        }

        public IEnumerable<MovieDto> ExpectedMovies()
        {
            return new List<MovieDto>
            {
                new MovieDto(FirstBloodId, title: "First Blood",description: "some description", year: "1992",  rating: 4),
                new MovieDto(AnimatrixId, title: "Animatrix",description: "some description", year: "1992", rating: 4),
                new MovieDto(BatmanId, title: "Batman Returns",description: "some description", year: "1992", rating: 4),
                new MovieDto(RoomId, title: "The Room",description: "some description", year: "1992", rating: 4),
            };
        }

        public async Task RemoveMovie(Guid movieId)
        {
            var movie = await DatabaseContext.Movies.FindAsync(movieId);
            if (movie is null)
            {
                return;
            }

            DatabaseContext.Movies.Remove(movie);
            await DatabaseContext.SaveChangesAsync();
        }

        public async Task InitializeAsync()
        {
            await PrepareDatabase();
        }

        public async Task DisposeAsync()
        {
            await CleanUpDatabaseAsync();
        }

        private async Task CleanUpDatabaseAsync()
        {
            foreach (var movieId in _movieIdsToDelete)
            {
                await RemoveMovie(movieId);
            }
        }

        private async Task PrepareDatabase()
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

    [CollectionDefinition(nameof(DatabaseCollection))]
    public class DatabaseCollection : ICollectionFixture<DatabaseIntegrationTestFixture>
    {
        // This class has no code, and is never created. Its purpose is simply
        // to be the place to apply [CollectionDefinition] and all the
        // ICollectionFixture<> interfaces.
    }
}
