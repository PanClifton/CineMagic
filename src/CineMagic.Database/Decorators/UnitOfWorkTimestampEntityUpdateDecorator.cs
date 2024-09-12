using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using CineMagic.Database.Extensions;
using CineMagic.Database.UnitOfWork;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CineMagic.Database.Decorators
{
    internal class UnitOfWorkTimestampEntityUpdateDecorator : IUnitOfWork
    {
        private readonly CineMagicContext _context;
        private readonly IUnitOfWork _unitOfWork;

        public UnitOfWorkTimestampEntityUpdateDecorator(CineMagicContext context, IUnitOfWork unitOfWork)
        {
            _context = context;
            _unitOfWork = unitOfWork;
        }

        public Task BeginTransactionAsync(CancellationToken cancellationToken)
        {
            return _unitOfWork.BeginTransactionAsync(cancellationToken);
        }

        public Task CommitTransactionAsync(CancellationToken cancellationToken)
        {
            return _unitOfWork.CommitTransactionAsync(cancellationToken);
        }

        public Task RollbackTransactionAsync(CancellationToken cancellationToken)
        {
            return _unitOfWork.RollbackTransactionAsync(cancellationToken);
        }

        public async Task SaveChangesAsync(CancellationToken cancellationToken)
        {
            List<EntityEntry<TimestampEntity>> timestampEntities = _context.ChangeTracker.Entries<TimestampEntity>()
                  .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified)
                  .ToList();

            foreach (var entry in timestampEntities)
            {
                entry.SetTimestamps();
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
