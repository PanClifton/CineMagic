using CineMagic.Database.Configurations;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicContext : DbContext
    {
        private readonly ContextConfiguration _contextConfiguration;     

        public CineMagicContext(ContextConfiguration configuration)
        {
            _contextConfiguration = configuration;          
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL(
                    _contextConfiguration.ReadWriteUserConnectionString
                );
            }
        }
    }
}
