using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Xml;

namespace CineMagic.Database.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CineMagicContext _context;

        public UnitOfWork(CineMagicContext context)
        {
            _context = context;
        }

        public async Task BeginTransactionAsync(CancellationToken cancellationToken)
        {            
            await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        public async Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            await _context.Database.CommitTransactionAsync(cancellationToken);
        }

        public async Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            await _context.Database.RollbackTransactionAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            var entries = _context.ChangeTracker.Entries().ToList();

            foreach (var entry in entries)
            {
                if (entry.Entity is TimestampEntity myEntity &&
                    entry.State == EntityState.Added)
                {
                    myEntity.CreatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync(cancellationToken);

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    Console.WriteLine("Entity was added");
                }
                else if (entry.State == EntityState.Modified)
                {
                    Console.WriteLine("Entity was modified");
                }
                else if (entry.State == EntityState.Deleted)
                {
                    Console.WriteLine("Entity was deleted");
                }
            }
        }
    }
}
