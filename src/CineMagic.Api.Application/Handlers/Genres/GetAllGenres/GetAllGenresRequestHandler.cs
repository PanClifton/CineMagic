using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace CineMagic.Api.Application.Handlers.Genres.GetAllGenres
{
    internal sealed class GetAllGenresRequestHandler : IRequestHandler<GetAllGenresRequest, Result<IEnumerable<GenreDto>>>
    {
        public static readonly string GET_ALL_GENRES_CACHE_KEY = nameof(GET_ALL_GENRES_CACHE_KEY);
        private readonly ILogger<GetAllGenresRequestHandler> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;
        private readonly IDistributedCache _distributedCache;


        public GetAllGenresRequestHandler(ILogger<GetAllGenresRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher, IDistributedCache distributedCache)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
            _distributedCache = distributedCache;
        }

        public async Task<Result<IEnumerable<GenreDto>>> Handle(GetAllGenresRequest request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Getting data from cache.");
            var cachedData = await _distributedCache.GetStringAsync(GET_ALL_GENRES_CACHE_KEY, cancellationToken);
            if (cachedData is not null) 
            {
                _logger.LogInformation("Data in cache.");
                var cachedGenres = JsonConvert.DeserializeObject<IEnumerable<GenreDto>>(cachedData);

                return Result.Ok(cachedGenres ?? []);
            }
            _logger.LogInformation("No data in cache... Querying database");
            return await _dataRequestDispatcher.ProcessAsync<GenreEntity, GenreDto>(request, cancellationToken);
        }
    }
}
