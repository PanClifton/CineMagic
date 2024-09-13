using Autofac;
using CineMagic.Database.Context;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Migrator
{
    public sealed class DatabaseMigrator : IStartable
    {
        private readonly CineMagicScaffoldContext _context;

        public DatabaseMigrator(CineMagicScaffoldContext context)
        {
            _context = context;
        }

        public void Start()
        {
            _context.Database.Migrate();
        }
    }
}
