using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineMagic.Database.Entities;
using CineMagic.Database.Extensions;

namespace CineMagic.Database.Interceptors
{
    internal class SaveChangesOnTimestampInterceptor : SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
        {
            if (eventData.Context is null)
            {
                return base.SavingChangesAsync(
                    eventData, result, cancellationToken);
            }

            IEnumerable<EntityEntry<TimestampEntity>> timestampEntities =
              eventData
                  .Context
                  .ChangeTracker
                  .Entries<TimestampEntity>()
                  .Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

            foreach (var entry in timestampEntities)
            {
                entry.SetTimestamps();
            }

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
