
using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CineMagic.Database.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        private DbSet<TEntity> _entities { get; }

        public Repository(CineMagicContext context)
        {
            _entities = context.Set<TEntity>();
        }

        public async Task DeletetAsync(TEntity entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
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
            var test = await _entities.AddAsync(entity);
        }

        public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
