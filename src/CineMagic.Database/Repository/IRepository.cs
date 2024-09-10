using CineMagic.Database.Entities;

namespace CineMagic.Database.Repository
{
    public interface IRepository<TEntity> where TEntity : Entity
    {
        Task<TEntity> GetByIdAsync(Guid Id, CancellationToken cancellationToken);
        IQueryable<TEntity> GetByAsync(Func<TEntity, bool> predicate, CancellationToken cancellationToken);
        Task InsertAsync(TEntity entity, CancellationToken cancellationToken);
        Task DeletetAsync(TEntity entity, CancellationToken cancellationToken);
        Task UpdateAsync(TEntity entity, CancellationToken cancellationToken);

    }
}
