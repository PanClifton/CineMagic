using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CineMagic.Database.Entities;
using MassTransit;
using Google.Protobuf.WellKnownTypes;
using CineMagic.Models.Messaging;
using CineMagic.Database.Extensions;
using Microsoft.Extensions.Logging;
using Org.BouncyCastle.Asn1.Cms;

namespace CineMagic.Database.Interceptors
{
    internal sealed class SaveChangesOnCachableInterceptor : SaveChangesInterceptor
    {
        private readonly IPublishEndpoint _endpoint;
        private readonly ILogger<SaveChangesOnTimestampInterceptor> _logger;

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

            var saveChangesResult =  await base.SavingChangesAsync(eventData, result, cancellationToken);
            _logger.LogInformation("Saved Changes.");
            foreach (var entry in cachableEntries)
            { 
                _logger.LogInformation($"[{DateTime.UtcNow.ToString("MM/dd/yyyy hh:mm:ss.fff tt")}] : Publising event {entry.Metadata.ClrType.Name}");
                await _endpoint.PublishCachableEntityUpdateMessage(entry);
            }
          
            return saveChangesResult;
        }
    }
}
