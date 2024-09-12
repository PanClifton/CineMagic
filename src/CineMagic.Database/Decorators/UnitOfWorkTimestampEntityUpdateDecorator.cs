using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using CineMagic.Database.UnitOfWork;
using Microsoft.EntityFrameworkCore;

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
            var timestampEntities = _context.ChangeTracker.Entries<TimestampEntity>()
                  .Where(e => e.State == EntityState.Added)
                  .ToList();

            foreach (var entry in timestampEntities)
            {
                entry.Entity.CreatedAt = DateTime.UtcNow;
            }

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
