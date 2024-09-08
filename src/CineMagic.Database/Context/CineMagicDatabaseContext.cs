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
    }
}
