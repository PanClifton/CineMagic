using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Genres.GetAllGenres
{
    internal sealed class GetAllGenresRequestHandler : IRequestHandler<GetAllGenresRequest, Result<IEnumerable<GenreDto>>>
    {
        private readonly ILogger<GetAllGenresRequestHandler> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public GetAllGenresRequestHandler(ILogger<GetAllGenresRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<IEnumerable<GenreDto>>> Handle(GetAllGenresRequest request, CancellationToken cancellationToken)
        {
            return await _dataRequestDispatcher.ProcessAsync<GenreEntity, GenreDto>(request, cancellationToken);
        }
    }
}
