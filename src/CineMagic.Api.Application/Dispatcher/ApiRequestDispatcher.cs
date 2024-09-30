using CineMagic.Api.Application.Extensions;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Application.Dispatcher
{
    internal class ApiRequestDispatcher : IApiRequestDispatcher
    {
        private readonly IMediator _mediator;

        public ApiRequestDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<ActionResult> ProcessAsync<Response>(IApiRequest<Response> request, CancellationToken cancellationToken)
        {
            return (await _mediator.Send(request, cancellationToken)).ToActionResult();
        }
    }
}
