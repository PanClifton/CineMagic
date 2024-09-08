using CineMagic.Database.Configurations;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicDatabaseContext : DbContext
    {       

        public DbSet<Movie> Movies { get; set; }

        public CineMagicDatabaseContext(DbContextOptions<CineMagicDatabaseContext> options) : base (options)
        {
        }   

        public CineMagicDatabaseContext() { }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(GetType().Assembly);
        }
    }
}
