using CineMagic.Database.Entities;
using CineMagic.Models.Messaging;
using MassTransit;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
namespace CineMagic.Database.Extensions
{
    internal static class IPublishEndpointExtensions
    {
        internal static Task PublishCachableEntityUpdateMessage(this IPublishEndpoint endpoint, EntityEntry<ICachableEntity> entityEntryCachableEntity) =>
             entityEntryCachableEntity.Metadata.ClrType.Name switch
             {
                 nameof(GenreEntity) => endpoint.Publish(new GenresEntityUpdatedMessage(nameof(GenreEntity), entityEntryCachableEntity.State.ToString())),
                 _ => throw new InvalidOperationException("Unsupported Entity.")
             };
    }

}
