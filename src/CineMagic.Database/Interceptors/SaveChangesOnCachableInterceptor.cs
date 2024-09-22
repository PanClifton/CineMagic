using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CineMagic.Database.Entities;
using MassTransit;
using Google.Protobuf.WellKnownTypes;
using CineMagic.Models.Messaging;
using CineMagic.Database.Extensions;

namespace CineMagic.Database.Interceptors
{
    internal sealed class SaveChangesOnCachableInterceptor : SaveChangesInterceptor
    {
        private readonly IPublishEndpoint _endpoint;

        public SaveChangesOnCachableInterceptor(IPublishEndpoint endpoint)
        {
            _endpoint = endpoint;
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
            await Task.Delay(2000);
            foreach (var entry in cachableEntries)
            { 
                await _endpoint.PublishCachableEntityUpdateMessage(entry);
            }

            return saveChangesResult;
        }
    }
}
