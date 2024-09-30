using CineMagic.Database.Entities;

namespace CineMagic.Integration.Tests.Database
{
    public class TestDataGenerator : IClassFixture<DatabaseIntegrationTestFixture>
    {
        private readonly DatabaseIntegrationTestFixture _fixture;

        public TestDataGenerator(DatabaseIntegrationTestFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task SeedAsync()
        {
            //await _fixture.DatabaseContext.Genres.AddRangeAsync(Genres);
            var comedy = _fixture.DatabaseContext.Genres.First(x => x.Id == Comedy.Id);
            var darkFantasy = _fixture.DatabaseContext.Genres.First(x => x.Id == DarkFantasy.Id);
            var cyberPunk = _fixture.DatabaseContext.Genres.First(x => x.Id == CyberPunk.Id);

            var tankGirl = CreateMovie(Guid.Parse("8ad95abf-e644-4551-8bdd-d6b138927070"), "Tank Girl", 18, "1995", cyberPunk);
            var matrix = CreateMovie( Guid.Parse("02c83a0a-e214-437c-bf38-116cad6235ef"), "Matrix", 18, "1999", cyberPunk);
            var beetlejuice = CreateMovie(Guid.Parse("1334055e-9fd2-4f63-aa64-ac5ecc9ba1de"), "Beetlejuice", 18, "!995", darkFantasy, comedy);


            await _fixture.DatabaseContext.Movies.AddRangeAsync(tankGirl, matrix, beetlejuice);
            await _fixture.DatabaseContext.SaveChangesAsync();
        }

        private static IEnumerable<MovieEntity> Movies => new List<MovieEntity>()
        {
            Beetlejuice,
            TankGirl,
            Matrix
        };

        private MovieEntity CreateMovie(Guid  id, string title, int ageRating, string year, params GenreEntity[] genres) => new ()
            {
                Id = id,
                AgeRating = ageRating,
                Title = title,
                Description = "some descr",
                Year = year,
                Genres = genres.ToList()
        };

    private static MovieEntity Beetlejuice =>
            new()
            {
                Id = Guid.Parse("7f58d5d8-d9cc-4ac7-9bce-1f0341601a61"),
                AgeRating = 13,
                Title = "Beetlejuice",
                Description = "some descr",
                Year = "1988"                       
            };



        private static MovieEntity TankGirl =>
            new()
            {
                Id = Guid.Parse("8ad95abf-e644-4551-8bdd-d6b138927070"),
                AgeRating = 18,
                Title = "Tank Grl",
                Description = "some descr",
                Year = "1995",
                Genres = new List<GenreEntity>() { CyberPunk }
            };

        private static MovieEntity Matrix =>
          new()
          {
              Id = Guid.Parse("9b7204c7-cb2b-4a2c-b724-1687b4df85c3"),
              AgeRating = 18,
              Title = "Matrix",
              Description = "some descr",
              Year = "1999",
          };

        private static IEnumerable<GenreEntity> Genres => new List<GenreEntity>()
        {
            SciFi,
            DarkFantasy,
            Action,
            Comedy,
            CyberPunk
        };

        private static GenreEntity SciFi => new GenreEntity() { Id = Guid.Parse("3e0c7bd4-0a7f-472e-a9f3-e1f900ad4af6"), Genre = "sci-fi" };
        private static GenreEntity DarkFantasy => new GenreEntity() { Id = Guid.Parse("6cc1a5a6-0540-4bee-804c-d0e22f74a257"), Genre = "dark fantasy" };
        private static GenreEntity Comedy => new GenreEntity() { Id = Guid.Parse("8ad95abf-e644-4551-8bdd-d6b138927070"), Genre = "comedy" };
        private static GenreEntity Action => new GenreEntity() { Id = Guid.Parse("1880b385-1ac5-42f5-971f-f0a4994ec84d"), Genre = "action" };
        private static GenreEntity CyberPunk => new GenreEntity() { Id = Guid.Parse("12e34661-1cb7-46f9-95da-99dd39627ffb"), Genre = "cyber punk" };
    }
}
