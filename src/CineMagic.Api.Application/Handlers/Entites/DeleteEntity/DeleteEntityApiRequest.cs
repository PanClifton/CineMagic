using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Entites.DeleteEntity;

public class DeleteEntityApiRequest<TEntity> : IApiRequest<Unit> where TEntity : Entity
{
    public DeleteEntityCommand<TEntity> DeleteCommand { get; }

    public DeleteEntityApiRequest(Guid movieId)
    {
        DeleteCommand = new DeleteEntityCommand<TEntity>(movieId);
    }
}
