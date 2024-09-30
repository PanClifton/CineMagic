using CineMagic.Api.Application.Managers;
using CineMagic.Api.Application.Validators;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Queries.Users.DoesUserHasOpenRent;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public class CreateRentRequestValidator : IApiRequestValidator
    {
        private readonly ILogger<CreateRentRequestValidator> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;
        private readonly IAuthUserManager _userManager;

        public CreateRentRequestValidator(ILogger<CreateRentRequestValidator> logger, IDataRequestDispatcher dataRequestDispatcher, IAuthUserManager userManager)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
            _userManager = userManager;
        }

        public async Task<Result<Unit>> ValidateAsync(IApiValidatableRequest apiValidatableRequest, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Validation started.");
            var createRentRequest = (CreateRentRequest)apiValidatableRequest;

            var loggedUser = await _userManager.GetCurrentlyLoggedUser();
            var doesUserHasOpenRentQueryResult = await _dataRequestDispatcher.ProcessAsync(new DoesUserHasOpenRentQuery(loggedUser.Value.Email), cancellationToken);

            if (doesUserHasOpenRentQueryResult.Value)
            {
                return Result.Fail("User has open rent already")
                             .WithErrorCode(CinerrorCode.Conflict);
            }

            return Result.Ok(Unit.Value);
        }
    }
}
