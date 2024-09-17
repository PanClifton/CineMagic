using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class MovieAddGenresApiRequestHandler : IRequestHandler<MovieAddGenresApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        private readonly ILogger<CreateMovieApiRequestHandler> _logger;

        public MovieAddGenresApiRequestHandler(ILogger<CreateMovieApiRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;          
        }

        public async Task<Result<Unit>> Handle(MovieAddGenresApiRequest request, CancellationToken cancellationToken)
        {            
            _logger.LogDebug("Movie adding genres started started.");
            return await _dataRequestDispatcher.ProcessAsync(request, cancellationToken);
        }
    }
}
