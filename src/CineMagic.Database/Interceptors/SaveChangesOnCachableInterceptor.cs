using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using CineMagic.Database.Entities;

namespace CineMagic.Database.Interceptors
{
    internal sealed class SaveChangesOnCachableInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
                                DbContextEventData eventData,
                                InterceptionResult<int> result,
                                CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(eventData, result, cancellationToken);
            }

            var timestampEntities = eventData
                          .Context
                          .ChangeTracker
                          .Entries<ICachableEntity>()
                          .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in timestampEntities)
            {
              
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
