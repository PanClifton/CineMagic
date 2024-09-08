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
              

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseMySQL("server=localhost;user=root;password=password;database=cine_magic_database");
        }
    }
}
