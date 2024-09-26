using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Users.RegisterUser
{
    public class RegisterUserRequestHandler : IRequestHandler<RegisterUserRequest, Result<Unit>>
    {
        public async Task<Result<Unit>> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
        {
            return Result.Ok(Unit.Value);
        }
    }
}
