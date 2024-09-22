using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer.Commands.Genres.CreateGenre;

public sealed record CreateGenreCommand : ICommandRequest
{
    public GenreDto GenreToCreate { get; }

    public CreateGenreCommand(GenreDto genreToCreate)
    {
        GenreToCreate = genreToCreate;
    }
}
