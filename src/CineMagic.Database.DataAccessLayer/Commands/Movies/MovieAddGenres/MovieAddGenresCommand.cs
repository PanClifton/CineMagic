using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;

public sealed record MovieAddGenresCommand : ICommandRequest
{  
    public Guid MovieId { get; }
    public Guid[] GenreIds { get; }

    public MovieAddGenresCommand(Guid movieId, Guid[] genreIds)
    {
        MovieId = movieId;
        GenreIds = genreIds;
    }   
}
