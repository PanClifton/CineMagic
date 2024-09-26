using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Users.CreateUser;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Users.RegisterUser
{
    public class RegisterUserRequestHandler : IRequestHandler<RegisterUserRequest, Result<Unit>>
    {
        private readonly ILogger<RegisterUserRequestHandler> _logger;
        
        private readonly IDataRequestDispatcher _dataRequestDispatcher;


        public RegisterUserRequestHandler(ILogger<RegisterUserRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;        
        }

        public async Task<Result<Unit>> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating user.");
            var email = Email.Create(request.Body.Email);
            var command = CreateUserCommand.Create(request.Body.FirstName, request.Body.LastName, email);
            var result = await _dataRequestDispatcher.ProcessAsync(command, cancellationToken);
            if (result.IsFailed)
            {
                return result;
            }
            return Result.Ok(Unit.Value);
        }
    }
}
