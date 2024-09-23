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

namespace CineMagic.Api.Application.Consumers
{
    public class GenresEntityUpdatedMessageConsumer : IConsumer<GenresEntityUpdatedMessage>
    {
        private readonly SemaphoreSlim _semaphore = new(1);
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
            // Saving changes to database in SaveChangesOnCachableInterceptor taking longer than publishing GenresEntityUpdatedMessage
            // Wait a litle bit.
            // To do: Investigate is there another way to do it
            await Task.Delay(300);

            _logger.LogInformation("Qerying data");

            var result = await _dataRequestDispatcher.ProcessAsync<GenreEntity, GenreDto>(new GetAllEntitiesQuery<GenreEntity>(), CancellationToken.None);
            if (result.IsFailed)
            {
                return;
            }

            try
            {
                await _semaphore.WaitAsync();
                await UpdateCache(result);
            }
            finally
            {
                _semaphore.Release();
            }

        }

        private async Task UpdateCache(Result<IEnumerable<GenreDto>> result)
        {
            if (result.ValueOrDefault.Any())
            {
                await _distributedCache.RemoveAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY);
                await _distributedCache.SetStringAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY, JsonConvert.SerializeObject(result.ValueOrDefault));
            }
            else
            {
                _logger.LogInformation("Empty genres collection received... Clearing cache.");
                await _distributedCache.RemoveAsync(GetAllGenresRequestHandler.GET_ALL_GENRES_CACHE_KEY);
            }
        }
    }
}
