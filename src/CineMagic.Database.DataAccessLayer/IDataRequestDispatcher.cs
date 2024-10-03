using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer
{
    public interface IDataRequestDispatcher
    {       
        Task<Result<IEnumerable<DTO>>> ProcessAsync<TEntity, DTO>(IQueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken) 
                    where TEntity : Entity
                    where DTO : DataTransferObject;

        Task<Result<DTO>> ProcessAsync<TEntity, DTO>(IQueryRequest<Result<TEntity>> request, CancellationToken cancellationToken)
                    where TEntity : Entity
                    where DTO : DataTransferObject;

        Task<Result<TResult>> ProcessAsync<TResult>(IQueryRequest<Result<TResult>> request, CancellationToken cancellationToken);    

        Task<Result<Unit>> ProcessAsync(ICommandRequest request, CancellationToken cancellationToken);
         
    }
}
