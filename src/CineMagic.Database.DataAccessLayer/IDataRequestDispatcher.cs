using CineMagic.Database.DataAccessLayer.Requests;
using FluentResults;

namespace CineMagic.Database.DataAccessLayer
{
    public interface IDataRequestDispatcher
    {
        Task<Result> ProcessAsync<TResponse>(DataRequest<TResponse> request, CancellationToken cancellationToken)
             where TResponse : Result;
    }
}
