using CineMagic.Api.Application.Managers;
using CineMagic.Common.StrongTypes.Extensions;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent;
using CineMagic.Database.DataAccessLayer.Queries.Users.GetUserByEmail;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public sealed class CreateRentRequestHandler : IRequestHandler<CreateRentRequest, Result<Unit>>
    {
        private readonly ILogger<CreateRentRequestHandler> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;
        private readonly IAuthUserManager _userManager;

        public CreateRentRequestHandler(ILogger<CreateRentRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher, IAuthUserManager userManager)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
            _userManager = userManager;
        }

        public async Task<Result<Unit>> Handle(CreateRentRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting logged user.");
            var currentlyLoggedUserResult = await _userManager.GetCurrentlyLoggedUser();
            if (currentlyLoggedUserResult.IsFailed)
            {
                return currentlyLoggedUserResult.ToResult();
            }

            _logger.LogInformation("Querying logged user.");
            var getUserByEmailQuery = new GetUserByEmailQuery(currentlyLoggedUserResult.Value.Email.ToEmail());
            var userResult = await _dataRequestDispatcher.ProcessAsync<UserEntity, UserDto>(getUserByEmailQuery, cancellationToken);
            if (userResult.IsFailed)
            {
                return userResult.ToResult();
            }

            _logger.LogInformation("Creating rent for user.");
            var createRentComand = new CreateRentCommand(userResult.Value.Id, request.MoviesToRentIds, request.RentedTo);
            var createRentResult = await _dataRequestDispatcher.ProcessAsync(createRentComand, cancellationToken);
            if (createRentResult.IsFailed)
            {
                return createRentResult;
            }

            return Result.Ok(Unit.Value);
        }
    }
}
