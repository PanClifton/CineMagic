using CineMagic.Database.Configurations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace CineMagic.Database.Context
{
    public sealed class CineMagicContext : CineMagicScaffoldContext
    {
        private readonly ContextConfiguration _contextConfiguration;
        private readonly IInterceptor[] _interceptors;

        public CineMagicContext(ContextConfiguration configuration, IInterceptor[] interceptors) : base(configuration)
        {
            _contextConfiguration = configuration;
            _interceptors = interceptors;
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder
                    .UseMySQL(_contextConfiguration.ReadWriteUserConnectionString)
                    .AddInterceptors(_interceptors);
            }
        }
    }
}
