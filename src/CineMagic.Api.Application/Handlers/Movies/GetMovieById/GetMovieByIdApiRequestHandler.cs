using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class GetMovieByIdApiRequestHandler : IRequestHandler<GetMovieByIdApiRequest, Result<MovieDto>>
    {
        private readonly ILogger<GetMovieByIdApiRequestHandler> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public GetMovieByIdApiRequestHandler(ILogger<GetMovieByIdApiRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<MovieDto>> Handle(GetMovieByIdApiRequest request, CancellationToken cancellationToken)
        {
            return await _dataRequestDispatcher.ProcessAsync<MovieEntity, MovieDto>(request, cancellationToken);
        }
    }
}
