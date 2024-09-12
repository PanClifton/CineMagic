using CineMagic.Database.Configurations;
using CineMagic.Database.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Context
{
    public class CineMagicContext : CineMagicScaffoldContext
    {
        private readonly ContextConfiguration _contextConfiguration;

        public CineMagicContext(ContextConfiguration configuration) : base(configuration)
        {
            _contextConfiguration = configuration;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL(
                    _contextConfiguration.RootUserConnectionString
                ).AddInterceptors(new SaveChangesOnTimestampInterceptor());
            }
        }
    }
}
