using CineMagic.Api.Application.Managers;
using CineMagic.Common.StrongTypes;
using CineMagic.Common.StrongTypes.Extensions;
using CineMagic.Database.Auth.Models;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.DataAccessLayer.Commands.Users.CreateUser;
using CineMagic.Database.Entities;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Data;

namespace CineMagic.Api.Application.Handlers.Users.RegisterUser
{
    public class RegisterUserRequestHandler : IRequestHandler<RegisterUserRequest, Result<Unit>>
    {
        private readonly ILogger<RegisterUserRequestHandler> _logger;

        private readonly IDataRequestDispatcher _dataRequestDispatcher;
        private readonly IAuthUserManager _userManager;

        public RegisterUserRequestHandler(ILogger<RegisterUserRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher, IAuthUserManager userManager)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
            _userManager = userManager;
        }

        public async Task<Result<Unit>> Handle(RegisterUserRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Creating system user.");
    
            var command = CreateUserCommand.Create(request.Body.FirstName, request.Body.LastName, request.Body.DateOfBirth, request.Body.Email.ToEmail());

            var databaseCommandResult = await _dataRequestDispatcher.ProcessAsync(command, cancellationToken);
            if (databaseCommandResult.IsFailed)
            {
                _logger.LogInformation("Creating system user failed.");
                return databaseCommandResult;
            }

            _logger.LogInformation("Creating auth user.");
            var authUser = new AuthUser()
            {
                Email = request.Body.Email,
                UserName = request.Body.Email,
            };

            var identityResult = await _userManager.CreateAsync(authUser, request.Body.Password);
            if (!identityResult.Value.Succeeded)
            {
                _logger.LogInformation("Creating auth user failed.");
                _logger.LogInformation("Deleting system user.");

                await _dataRequestDispatcher.ProcessAsync(new DeleteEntityCommand<UserEntity>(command.UserToCreate.Id), cancellationToken);
                return Result.Fail("Creating auth user failed.")
                    .WithErrorCode(CinerrorCode.Conflict)
                    .WithErrors(identityResult.Value.Errors.Select(x => x.Description));
            }

            return Result.Ok(Unit.Value);
        }
    }
}
