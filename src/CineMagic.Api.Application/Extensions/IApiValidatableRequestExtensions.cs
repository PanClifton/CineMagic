using CineMagic.Api.Application.Handlers.Rents.CreateRent;
using CineMagic.Api.Application.Validators;
using MediatR;

namespace CineMagic.Api.Application.Extensions
{
    internal static class IApiValidatableRequestExtensions
    {
        internal static TResult CastTo<TResult>(this IApiValidatableRequest request) where TResult : IApiValidatableRequest
        {
            if (request is not TResult castedRequest)
            {
                throw new ArgumentException("Todo");
            }

            return castedRequest;
        }
    }
}
