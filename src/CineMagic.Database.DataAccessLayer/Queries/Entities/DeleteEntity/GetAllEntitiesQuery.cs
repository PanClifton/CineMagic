using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;

public sealed record GetAllEntitiesQuery<TEntity> : IQueryRequest<Result<IEnumerable<TEntity>>> where TEntity : Entity
{
    public GetAllEntitiesQuery()
    {

    }
}
