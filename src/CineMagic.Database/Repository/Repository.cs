
using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CineMagic.Database.Repository
{
    internal sealed class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        private DbSet<TEntity> _entities { get; }

        public Repository(CineMagicContext context)
        {
            _entities = context.Set<TEntity>();
        }

        public void Remove(TEntity entity)
        {
            _entities.Remove(entity);
        }

        public IQueryable<TEntity> GetByAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken)
        {
            return _entities.Where(predicate);
        }

        public Task<TEntity?> GetByIdAsync(Guid Id, CancellationToken cancellationToken)
        {
            return _entities.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task InsertAsync(TEntity entity, CancellationToken cancellationToken)
        {
            await _entities.AddAsync(entity, cancellationToken);
        }

        public void Update(TEntity entity, CancellationToken cancellationToken)
        {
            _entities.Update(entity);
        }
    }
}
