using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicScaffoldContext : DbContext
    {
        public DbSet<MovieEntity> Movies { get; set; }

        public CineMagicScaffoldContext(DbContextOptions<CineMagicScaffoldContext> options) : base(options)
        {
        }
    }
}
