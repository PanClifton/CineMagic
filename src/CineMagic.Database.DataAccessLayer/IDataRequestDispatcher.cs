using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer
{
    public interface IDataRequestDispatcher
    {       
        Task<Result<IEnumerable<DTO>>> ProcessAsync<TEntity, DTO>(QueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken) 
                    where TEntity : Entity
                    where DTO : DataTransferObject;

        Task<Result<DTO>> ProcessAsync<TEntity, DTO>(QueryRequest<Result<TEntity>> request, CancellationToken cancellationToken)
                    where TEntity : Entity
                    where DTO : DataTransferObject;

        Task<Result<Unit>> ProcessAsync(ICommandRequest request, CancellationToken cancellationToken);
         
    }
}
