using CineMagic.Api.Application.Extensions;
using CineMagic.Api.Application.Validators;
using CineMagic.Common.Utils.Factory;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Application.Dispatcher
{
    internal class ApiRequestDispatcher : IApiRequestDispatcher
    {
        private readonly IFactory<Type, IApiRequestValidator> _validationFactory;
        private readonly IMediator _mediator;

        public ApiRequestDispatcher(IMediator mediator, IFactory<Type, IApiRequestValidator> validationFactory)
        {
            _mediator = mediator;
            _validationFactory = validationFactory;
        }

        public async Task<ActionResult> ProcessAsync<Response>(IApiRequest<Response> request, CancellationToken cancellationToken)
        {
            var validationResult = await ValidateAsync(request, cancellationToken);            
            if (validationResult.IsFailed)
            {
                return validationResult.ToActionResult();
            }         

            return (await _mediator.Send(request, cancellationToken)).ToActionResult();
        }

        private async Task<Result<Unit>> ValidateAsync<Response>(IApiRequest<Response> request, CancellationToken cancellationToken)
        {
            if (request is not IApiValidatableRequest apiValidatableRequest)
            {
                return Result.Ok();
            }
                        
            return await _validationFactory
                            .Build(request.GetType())
                            .ValidateAsync(apiValidatableRequest, cancellationToken);
        }
    }
}
