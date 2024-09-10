
using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.Repository
{
    public class Repository<TEntity> : IRepository<TEntity> where TEntity : Entity
    {
        private DbSet<TEntity> _entities { get; }
        private readonly CineMagicContext _context;

        public Repository(CineMagicContext context)
        {
            _context = context;
            _entities = _context.Set<TEntity>();
        }

        public async Task DeletetAsync(TEntity entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public IQueryable<TEntity> GetByAsync(Func<TEntity, bool> predicate, CancellationToken cancellationToken)
        {
            return _entities.Where(predicate).AsQueryable();
        }

        public Task<TEntity> GetByIdAsync(Guid Id, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public async Task InsertAsync(TEntity entity, CancellationToken cancellationToken)
        {
            await _entities.AddAsync(entity);
        }

        public Task UpdateAsync(TEntity entity, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
