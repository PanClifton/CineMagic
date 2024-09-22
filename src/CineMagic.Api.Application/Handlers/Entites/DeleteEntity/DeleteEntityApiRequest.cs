using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Entites.DeleteEntity;

public class DeleteEntityApiRequest : IApiRequest<Unit>
{
    public ICommandRequest DeleteCommand { get; }

    public string EntityToBeDeleted { get; }

    private DeleteEntityApiRequest(ICommandRequest deleteCommand, string entityToBeDeleted)
    {
        DeleteCommand = deleteCommand;
        EntityToBeDeleted = entityToBeDeleted;
    }

    public static DeleteEntityApiRequest CreateDeleteFor<TEntity>(Guid movieId) where TEntity : Entity
        => new DeleteEntityApiRequest(new DeleteEntityCommand<TEntity>(movieId), typeof(TEntity).Name);
}
