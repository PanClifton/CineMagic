using CineMagic.Database.Configurations;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Reflection.Metadata;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CineMagic.Database.Context
{
    public class CineMagicDatabaseContext : DbContext
    {
        private readonly ContextConfiguration _contextConfiguration;

        public DbSet<Movie> Movies { get; set; }

        public CineMagicDatabaseContext(ContextConfiguration configuration)
        {
            _contextConfiguration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL(_contextConfiguration.ConnectionString);
        }
    }
}
