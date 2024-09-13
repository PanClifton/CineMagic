using Autofac;
using CineMagic.Database.Context;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Modules;
using CineMagic.Database.Entities;
using CineMagic.Database.Modules;
using CineMagic.Integration.Tests.Database;
using CineMagic.Models.DataTransferObjects;
using Microsoft.Extensions.Configuration;

namespace CineMagic.Integration.Tests.DataAccess
{
    public class DataAccessIntegrationTestFixture : IAsyncLifetime
    {
        private readonly List<Guid> _movieIdsToDelete = new();
        public CineMagicContext DatabaseContext { get; }

        public readonly Guid BatmanId = Guid.NewGuid();
        public readonly Guid FirstBloodId = Guid.NewGuid();
        public readonly Guid AnimatrixId = Guid.NewGuid();
        public readonly Guid RoomId = Guid.NewGuid();

        public IDataRequestDispatcher DataRequestDispatcher { get; }

        public DataAccessIntegrationTestFixture()
        {
            var _container = CreateAutofacContainerBuilder();

            DataRequestDispatcher = _container.Resolve<IDataRequestDispatcher>();
            DatabaseContext = _container.Resolve<CineMagicContext>();
        }

        private static IContainer CreateAutofacContainerBuilder()
        {
            var configuration = new ConfigurationBuilder()
                          .AddUserSecrets<DatabaseIntegrationTestFixture>()
                          .Build();

            var builder = new ContainerBuilder();
            builder.RegisterInstance<IConfiguration>(configuration);

            builder.RegisterModule(new DatabaseModule());
            builder.RegisterModule(new DataAccessLayerModule());
            return builder.Build();
        }

        public async Task InitializeAsync()
        {
            await PrepareDatabase();
        }

        public async Task DisposeAsync()
        {
            await CleanUpDatabaseAsync();
        }

        public void AddMovieIdToCleanup(Guid movieId)
        {
            _movieIdsToDelete.Add(movieId);
        }

        public MovieDto CreateMovie()
        {
            var movie = new MovieDto(Guid.NewGuid(), "Terminator", "description", "1980", "scfi", 5);
            _movieIdsToDelete.Add(movie.Id);

            return movie;
        }

        public IEnumerable<MovieDto> ExpectedMovies()
        {
            return new List<MovieDto>
            {
                new MovieDto(FirstBloodId, title: "First Blood",description: "some description", year: "1992", genre: "Action", rating: 4),
                new MovieDto(AnimatrixId, title: "Animatrix",description: "some description", year: "1992", genre: "Action", rating: 4),
                new MovieDto(BatmanId, title: "Batman Returns",description: "some description", year: "1992", genre: "Action", rating: 4),
                new MovieDto(RoomId, title: "The Room",description: "some description", year: "1992", genre: "Action", rating: 4),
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

        private async Task PrepareDatabase()
        {
            var rambo = CreateDummyMovieEntity(movieId: FirstBloodId, title: "First Blood");
            var animatrix = CreateDummyMovieEntity(movieId: AnimatrixId, title: "Animatrix");
            var batman = CreateDummyMovieEntity(movieId: BatmanId);
            var room = CreateDummyMovieEntity(movieId: RoomId, title: "The Room");

            await DatabaseContext.Movies.AddRangeAsync(rambo, animatrix, batman, room);
            await DatabaseContext.SaveChangesAsync();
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
    }
}
