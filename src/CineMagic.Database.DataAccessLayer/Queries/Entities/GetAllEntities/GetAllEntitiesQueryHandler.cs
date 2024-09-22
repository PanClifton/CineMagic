using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Entities.GetAllEntities
{
    public sealed class GetAllEntitiesQueryHandler<TEntity> : IRequestHandler<GetAllEntitiesQuery<TEntity>, Result<IEnumerable<TEntity>>> where TEntity : Entity
    {
        private readonly IRepository<TEntity> _repository;

        public GetAllEntitiesQueryHandler(IRepository<TEntity> repository)
        {
            _repository = repository;
        }

        public async Task<Result<IEnumerable<TEntity>>> Handle(GetAllEntitiesQuery<TEntity> request, CancellationToken cancellationToken)
        {
            var entities = await _repository.Where(x => true, cancellationToken).ToListAsync(cancellationToken);
            return Result.Ok(entities.AsEnumerable());
        }
    }
}
