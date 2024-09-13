using CineMagic.Database.Entities;
using System.Linq.Expressions;

namespace CineMagic.Database.Repository
{
    public interface IRepository<TEntity> where TEntity : Entity
    {
        Task<TEntity?> GetByIdAsync(Guid Id, CancellationToken cancellationToken);

        IQueryable<TEntity> GetByAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken);
        
        Task InsertAsync(TEntity entity, CancellationToken cancellationToken);
        
        void Remove(TEntity entity);
        
        void Update(TEntity entity, CancellationToken cancellationToken);
    }
}
