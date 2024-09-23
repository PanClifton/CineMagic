using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CineMagic.Database.Entities;
using MassTransit;
using CineMagic.Database.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore.ChangeTracking;


namespace CineMagic.Database.Interceptors
{
    internal sealed class SaveChangesOnCachableInterceptor : SaveChangesInterceptor
    {
        private readonly IPublishEndpoint _endpoint;
        private readonly ILogger<SaveChangesOnTimestampInterceptor> _logger;
        private readonly List<EntityEntry<ICachableEntity>> _entities = new List<EntityEntry<ICachableEntity>>();
       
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
            _entities.Clear();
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
                                                 e.State == EntityState.Deleted);

            _entities.AddRange(cachableEntries);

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
                        
            foreach (var entry in _entities)
            {
                _logger.LogInformation($"[{DateTime.UtcNow.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}] : Publising event {entry.Metadata.ClrType.Name}");
                await _endpoint.PublishCachableEntityUpdateMessage(entry);
            }

            return await base.SavedChangesAsync(eventData, result, cancellationToken); ;
        }      
    }
}
