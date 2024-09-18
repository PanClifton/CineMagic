using FluentResults;
using MediatR;

namespace CineMagic.Database.UnitOfWork
{
    public interface IUnitOfWork
    {
        Task<Result<Unit>> SaveChangesAsync(CancellationToken cancellationToken);
        Task BeginTransactionAsync(CancellationToken cancellationToken);
        Task RollbackTransactionAsync(CancellationToken cancellationToken);
        Task CommitTransactionAsync(CancellationToken cancellationToken);
    }
}
