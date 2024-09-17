using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.Entities;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class DeleteMovieApiRequestHandler : IRequestHandler<DeleteMovieApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        private readonly ILogger<DeleteMovieApiRequestHandler> _logger;

        public DeleteMovieApiRequestHandler(ILogger<DeleteMovieApiRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;          
        }

        public async Task<Result<Unit>> Handle(DeleteMovieApiRequest request, CancellationToken cancellationToken)
        {
            var command = new DeleteEntityCommand<MovieEntity>(request.MovieId);
            _logger.LogDebug("Movie creation started.");
            return await _dataRequestDispatcher.ProcessAsync(command, cancellationToken);
        }
    }
}
