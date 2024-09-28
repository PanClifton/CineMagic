using CineMagic.Api.Application.Extensions;
using CineMagic.Api.Application.Validators;
using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public class CreateRentRequestValidator : IApiRequestValidator
    {
        public async Task<Result<Unit>> ValidateAsync(IApiValidatableRequest apiValidatableRequest, CancellationToken cancellationToken)
        {
            var test = (CreateRentRequest)apiValidatableRequest;
            var createRentRequest = apiValidatableRequest.CastTo<CreateRentRequest>();

            return Result.Ok(Unit.Value);
        }
    }
}
