using CineMagic.Database.Configurations;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicScaffoldContext : DbContext
    {
        private readonly ContextConfiguration _contextConfiguration;

        public DbSet<MovieEntity> Movies { get; set; }
        public DbSet<GenreEntity> Genres { get; set; }

        public CineMagicScaffoldContext(ContextConfiguration configuration)
        {
            _contextConfiguration = configuration;          
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL(
                    _contextConfiguration.RootUserConnectionString
                );
            }
        }     
    }
}
