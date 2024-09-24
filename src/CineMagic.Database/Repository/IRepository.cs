using CineMagic.Database.Entities;
using System.Linq.Expressions;

namespace CineMagic.Database.Repository
{
    public interface IRepository<TEntity> where TEntity : Entity
    {
        Task<TEntity?> FirstOrDefaultAsync(Guid Id, CancellationToken cancellationToken);

        IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate);
        
        Task InsertAsync(TEntity entity, CancellationToken cancellationToken);
        
        Task RemoveAsync(Guid id);
        
        void Update(TEntity entity);
    }
}
