using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Validators
{
    public interface IApiRequestValidator
    {
        Task<Result<Unit>> ValidateAsync(IApiValidatableRequest apiValidatableRequest, CancellationToken cancellationToken);
    }

    public interface IApiValidatableRequest { }
}
