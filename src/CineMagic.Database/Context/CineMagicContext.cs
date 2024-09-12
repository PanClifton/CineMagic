using CineMagic.Database.Configurations;
using CineMagic.Database.Interceptors;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CineMagic.Database.Context
{
    public class CineMagicContext : CineMagicScaffoldContext
    {
        private readonly ContextConfiguration _contextConfiguration;
        private readonly SaveChangesInterceptor[] _interceptors;
        public CineMagicContext(ContextConfiguration configuration, SaveChangesInterceptor[] interceptors) : base(configuration)
        {
            _contextConfiguration = configuration;
            _interceptors = interceptors;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseMySQL(
                    _contextConfiguration.RootUserConnectionString
                ).AddInterceptors(_interceptors);
            }
        }
    }
}
