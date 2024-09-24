using CineMagic.Database.Entities;
using CineMagic.Database.Models;
using CineMagic.Models.Messaging;
using MassTransit;

namespace CineMagic.Database.Extensions
{
    internal static class IPublishEndpointExtensions
    {
        internal static Task PublishCachableEntityUpdateMessage(this IPublishEndpoint endpoint, EntityInfo entityEntryCachableEntity) =>
             entityEntryCachableEntity.EntityName switch
             {
                 nameof(GenreEntity) => endpoint.Publish(new GenresEntityUpdatedMessage(nameof(GenreEntity), entityEntryCachableEntity.EntityState.ToString())),
                 _ => Task.CompletedTask
             };
    }
}
