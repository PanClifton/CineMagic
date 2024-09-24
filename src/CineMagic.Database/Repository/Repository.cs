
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

        public async Task RemoveAsync(Guid id)
        {
            var entity = await _entities.SingleOrDefaultAsync(x => x.Id == id);
            if (entity is not null)
            {
                _entities.Remove(entity);
            }
        }

        public IQueryable<TEntity> Where(Expression<Func<TEntity, bool>> predicate)
        {
            return _entities.Where(predicate);
        }

        public Task<TEntity?> FirstOrDefaultAsync(Guid Id, CancellationToken cancellationToken)
        {
            return _entities.FirstOrDefaultAsync(x => x.Id == Id);
        }

        public async Task InsertAsync(TEntity entity, CancellationToken cancellationToken)
        {
            await _entities.AddAsync(entity, cancellationToken);
        }

        public void Update(TEntity entity)
        {
            _entities.Update(entity);
        }
    }
}
