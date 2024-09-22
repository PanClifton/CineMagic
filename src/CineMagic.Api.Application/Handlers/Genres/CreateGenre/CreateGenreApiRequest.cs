using CineMagic.Database.DataAccessLayer.Commands.Genres.CreateGenre;
using CineMagic.Models.DataTransferObjects;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Genres.CreateGenre
{
    public sealed record CreateGenreApiRequest : IApiRequest<Unit>
    {
        public string Genre { get; }

        public CreateGenreApiRequest(string genre)
        {
            Genre = genre;
        }

        public static implicit operator CreateGenreCommand(CreateGenreApiRequest createGenreRequest)
        {
            return new(new GenreDto(createGenreRequest.Genre));
        }
    }
}
