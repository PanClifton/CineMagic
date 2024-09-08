using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System.Reflection.Metadata;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace CineMagic.Database.Context
{
    public class CineMagicDatabaseContext : DbContext
    {
        public DbSet<Movie> Movies { get; set; }

        public CineMagicDatabaseContext(DbContextOptions<CineMagicDatabaseContext> options) : base(options)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=localhost;database=library;user=user;password=password");
        }
    }
}
