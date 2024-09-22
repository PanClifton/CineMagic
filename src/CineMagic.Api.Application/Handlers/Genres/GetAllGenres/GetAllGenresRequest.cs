using CineMagic.Database.DataAccessLayer.Commands.Entities.GetAllEntities;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Api.Application.Handlers.Genres.GetAllGenres;

public sealed class GetAllGenresRequest : IApiRequest<IEnumerable<GenreDto>>
{
    public GetAllGenresRequest()
    {

    }

    public static implicit operator GetAllEntitiesQuery<GenreEntity>(GetAllGenresRequest movieAddGenresApiRequest)
    {
        return new();
    }
}

