using CineMagic.Api.Application.Managers;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent;
using CineMagic.Database.DataAccessLayer.Queries.Movie.GetAgeRestrictedMovies;
using CineMagic.Database.DataAccessLayer.Queries.Users.DoesUserHasOpenRent;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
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

            _logger.LogInformation("Checking if user has open rent.");
            var doesUserHasOpenRentQueryResult = await _dataRequestDispatcher.ProcessAsync(new DoesUserHasOpenRentQuery(currentlyLoggedUserResult.Value.Email), cancellationToken);
            if (doesUserHasOpenRentQueryResult.Value)
            {
                return Result.Fail("User has open rent already")
                             .WithErrorCode(CinerrorCode.Conflict);
            }

            _logger.LogInformation("Checking movies age restrictions.");
            var ageRestrictedMoviesResult = await CheckAgeRestrictedMoviesAsync(request, currentlyLoggedUserResult, cancellationToken);
            if (ageRestrictedMoviesResult.IsFailed)
            {
                return ageRestrictedMoviesResult.ToResult();
            }

            _logger.LogInformation("Creating rent for user.");
            var createRentComand = new CreateRentCommand(currentlyLoggedUserResult.Value.Id, request.MoviesToRentIds, request.RentedTo);
            var createRentResult = await _dataRequestDispatcher.ProcessAsync(createRentComand, cancellationToken);
            if (createRentResult.IsFailed)
            {
                return createRentResult;
            }

            return Result.Ok(Unit.Value);
        }

        private async Task<Result<IEnumerable<MovieEntity>>> CheckAgeRestrictedMoviesAsync(CreateRentRequest request, Result<UserDto> currentlyLoggedUserResult, CancellationToken cancellationToken)
        {
            var restrictedMovies = new GetAgeRestrictedMoviesQuery(currentlyLoggedUserResult.Value.DateOfBirth.GetAge(), request.MoviesToRentIds);
            var restrictedMoviesResult = await _dataRequestDispatcher.ProcessAsync(restrictedMovies, cancellationToken);

            if (restrictedMoviesResult.IsFailed ||
                !restrictedMoviesResult.Value.Any())
            {
                return restrictedMoviesResult;
            }

            var failedResult = Result.Fail("Age rating error.")
                .WithErrorCode(CinerrorCode.Valdation);

            restrictedMoviesResult.Value.ToList()
                 .ForEach(movie => failedResult.WithError($"Movie: '{movie.Title}', age rating: '{movie.AgeRating}'"));

            return failedResult;
        }
    }
}
