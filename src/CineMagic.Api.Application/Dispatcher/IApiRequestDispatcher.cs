using FluentResults;

namespace CineMagic.Api.Application.Dispatcher
{
    public interface IApiRequestDispatcher
    {
        Task<Result<Response>> ProcessAsync<Response>(IApiRequest<Response> request, CancellationToken cancellationToken);
    }
}
