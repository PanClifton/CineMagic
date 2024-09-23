using CineMagic.Api.Application.Handlers.Genres.GetAllGenres;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Entities.GetAllEntities;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Models.Messaging;
using FluentResults;
using MassTransit;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Threading;

namespace CineMagic.Api.Application.Consumers
{
    public class GenresEntityUpdatedMessageConsumer : IConsumer<GenresEntityUpdatedMessage>
    {
        private readonly ILogger<GenresEntityUpdatedMessageConsumer> _logger;
        private readonly IDistributedCache _distributedCache;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public GenresEntityUpdatedMessageConsumer(ILogger<GenresEntityUpdatedMessageConsumer> logger, IDistributedCache distributedCache, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _distributedCache = distributedCache;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task Consume(ConsumeContext<GenresEntityUpdatedMessage> context)
        {
            var json = JsonConvert.SerializeObject(context.Message, Formatting.Indented);
            _logger.LogInformation($"[{DateTime.UtcNow.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}] : Message received: {Environment.NewLine}{json}");

            // Note:
            // Saving changes to database in SaveChangesOnCachableInterceptor taking longer that publishing GenresEntityUpdatedMessage
            // Wait litle bit.
            // To do: Investigat is ther another way to do it
            await Task.Delay(300);          

            _logger.LogInformation("Qerying data");
          
            var result = await _dataRequestDispatcher.ProcessAsync<GenreEntity, GenreDto>(new GetAllEntitiesQuery<GenreEntity>(), CancellationToken.None);
            if (result.IsFailed)
            {
                return;
            }
            if (result.ValueOrDefault.Any())
            {
                var body = JsonConvert.SerializeObject(result.ValueOrDefault, Formatting.Indented);
                _logger.LogInformation($"Caching data:{Environment.NewLine}{body}");
                await _distributedCache.RemoveAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY);
                await _distributedCache.SetStringAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY, JsonConvert.SerializeObject(result.ValueOrDefault));
            }
            else
            {
                _logger.LogInformation("Empty genres collection received... Clearing cache.");
                await _distributedCache.RemoveAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY);
            }
        }

        private async Task<IEnumerable<GenreDto>> GetCachedGenres()
        {
            var cachedData = await _distributedCache.GetStringAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY);
            if (cachedData is null)
            {
                return Enumerable.Empty<GenreDto>();
            }

            return JsonConvert.DeserializeObject<IEnumerable<GenreDto>>(cachedData);
        }

        // to test
        // start up app with one gnere
        // delete genre outcome infite loop
        private async Task<Result<IEnumerable<GenreDto>>> GetAllGenresAsync(IEnumerable<GenreDto> cachedData, int recursiveLoopCounter)
        {
            recursiveLoopCounter++;
            var result = await _dataRequestDispatcher.ProcessAsync<GenreEntity, GenreDto>(new GetAllEntitiesQuery<GenreEntity>(), CancellationToken.None);
            if (result.IsFailed)
            {
                var body = JsonConvert.SerializeObject(result.Errors, Formatting.Indented);
                _logger.LogInformation($"Fail:{body}");
                return result;
            }
            var isCountEqual = result.ValueOrDefault.Count() == cachedData.Count();
            var isCollectionEqal = cachedData.All(result.ValueOrDefault.Contains);

            _logger.LogInformation($"Cached data:{Environment.NewLine}{JsonConvert.SerializeObject(cachedData, Formatting.Indented)}");
            _logger.LogInformation($"database data:{Environment.NewLine}{JsonConvert.SerializeObject(result.ValueOrDefault, Formatting.Indented)}");
            if ((isCountEqual &&
                isCollectionEqal) &&
                recursiveLoopCounter < 5)
            {
                _logger.LogInformation($"Same collection detected. isCountEqual:{isCountEqual},isCollectionEqal:{isCollectionEqal} ");
                await Task.Delay(100);
                return await GetAllGenresAsync(cachedData, recursiveLoopCounter);

            }
            _logger.LogInformation($"isCountEqual:{isCountEqual},isCollectionEqal:{isCollectionEqal} ");
            return result;
        }
    }
}
