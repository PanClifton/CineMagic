using FluentResults;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Application.Dispatcher
{
    public interface IApiRequestDispatcher
    {
        Task<ActionResult> ProcessAsync<Response>(IApiRequest<Response> request, CancellationToken cancellationToken);
    }
}
