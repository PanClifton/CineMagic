using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class CreateMovieApiRequestHandler : IRequestHandler<CreateMovieApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        private readonly ILogger<CreateMovieApiRequestHandler> _logger;

        public CreateMovieApiRequestHandler(ILogger<CreateMovieApiRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;          
        }

        public async Task<Result<Unit>> Handle(CreateMovieApiRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateMovieCommand(request.MovieToCreate.ToMovieDto());
            _logger.LogDebug("Movie creation started.");
            return await _dataRequestDispatcher.ProcessAsync(command, cancellationToken);
        }
    }
}
