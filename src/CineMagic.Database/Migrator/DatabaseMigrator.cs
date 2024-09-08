using Autofac;
using CineMagic.Database.Context;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Migrator
{
    public class DatabaseMigrator : IStartable
    {
        private readonly CineMagicDatabaseContext _context;

        public DatabaseMigrator(CineMagicDatabaseContext context)
        {
            _context = context;
        }

        public void Start()
        {
            _context.Database.Migrate();
        }
    }
}
