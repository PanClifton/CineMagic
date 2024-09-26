using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;

namespace CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;

public sealed record DeleteEntityCommand<TEntity> : ICommandRequest where TEntity : Entity
{
    public Guid EntityId { get; }

    public DeleteEntityCommand(Guid entityId)
    {
        EntityId = entityId;
    }
}
