using CineMagic.Api.Application.Managers;
using CineMagic.Database.DataAccessLayer;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public class CreateRentRequestHandler : IRequestHandler<CreateRentRequest, Result<Unit>>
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
            var currentlyLoggedUserResult = await _userManager.GetCurrentlyLoggedUser();
            if (currentlyLoggedUserResult.IsFailed)
            {
                return Result.Fail(currentlyLoggedUserResult.Errors);
            }

            return Result.Ok(Unit.Value);
        }
    }
}
