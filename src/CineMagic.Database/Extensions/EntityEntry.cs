using CineMagic.Database.Entities;
using CineMagic.Models.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace CineMagic.Database.Extensions
{
    internal static class EntityEntry
    {
        internal static void SetTimestamps(this EntityEntry<TimestampEntity> entityEntryTimestampEntity)
        {
            if (entityEntryTimestampEntity.State == EntityState.Added)
            {
                entityEntryTimestampEntity.Entity.CreatedAt = DateTime.UtcNow;
            }
            if (entityEntryTimestampEntity.State == EntityState.Modified)
            {
                entityEntryTimestampEntity.Entity.LastUpdatedAt = DateTime.UtcNow;
            }
        }

        internal static CachableEntityUpdatedMessage ToCachableEntityUpdatedMessage(this EntityEntry<ICachableEntity> entityEntryCachableEntity) =>
            entityEntryCachableEntity.Metadata.ClrType.Name switch
            {
                nameof(GenreEntity) => new GenresEntityUpdatedMessage(nameof(GenreEntity)),
                _ => throw new InvalidOperationException("Unsupported Entity.")
            };
       
    }
}
