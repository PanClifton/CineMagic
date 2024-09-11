using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer
{
    public interface IDataRequestDispatcher
    {       
        Task<Result> ProcessAsync<TEntity>(QueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken) where TEntity : Entity;

        Task<Result<DTO>> ProcessAsync<TEntity, DTO>(QueryRequest<Result<TEntity>> request, CancellationToken cancellationToken)
                    where TEntity : Entity
                    where DTO : DataTransferObject;
    }
}
