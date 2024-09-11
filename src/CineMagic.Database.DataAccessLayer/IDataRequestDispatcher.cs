using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer
{
    public interface IDataRequestDispatcher
    {       
        Task<Result> ProcessAsync<TResponse, TEntity>(QueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken) where TEntity : Entity;

        Task<Result> ProcessAsync<TResponse, TEntity>(QueryRequest<Result<TEntity>> request, CancellationToken cancellationToken) where TEntity : Entity;
    }
}
