using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CineMagic.Database.Entities;
using MassTransit;
using CineMagic.Database.Extensions;
using Microsoft.Extensions.Logging;
using CineMagic.Database.Models;

namespace CineMagic.Database.Interceptors
{
    internal sealed class SaveChangesOnCachableInterceptor : SaveChangesInterceptor
    {
        private readonly IPublishEndpoint _endpoint;
        private readonly ILogger<SaveChangesOnTimestampInterceptor> _logger;
        private readonly List<EntityInfo> _entityInfos = new List<EntityInfo>();
       
        public SaveChangesOnCachableInterceptor(IPublishEndpoint endpoint, ILogger<SaveChangesOnTimestampInterceptor> logger)
        {
            _endpoint = endpoint;
            _logger = logger;
        }

        public override async ValueTask<InterceptionResult<int>> SavingChangesAsync(
                      DbContextEventData eventData,
                      InterceptionResult<int> result,
                      CancellationToken cancellationToken = default)
        {
            _entityInfos.Clear();
            if (eventData.Context is null)
            {
                return await base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            var cachableEntries = eventData
                                     .Context
                                     .ChangeTracker
                                     .Entries<ICachableEntity>()
                                     .Where(e => e.State == EntityState.Added ||
                                                 e.State == EntityState.Modified ||
                                                 e.State == EntityState.Deleted)
                                     .Select(e => new EntityInfo(e.Metadata.ClrType.Name, e.State));

            _entityInfos.AddRange(cachableEntries);

            return await base.SavingChangesAsync(eventData, result, cancellationToken);
        }      
      
        public override async ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData,
            int result,
            CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return await base.SavedChangesAsync(eventData, result, cancellationToken);
            }        
                        
            foreach (var entityInfo in _entityInfos)
            {
                _logger.LogDebug($"Publising event {entityInfo.EntityName}.{entityInfo.EntityState} ...");
                await _endpoint.PublishCachableEntityUpdateMessage(entityInfo);
            }

            return await base.SavedChangesAsync(eventData, result, cancellationToken); ;
        }      
    }
}
