using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;

public sealed record DeleteMovieCommand : ICommandRequest
{
    public Guid MovieId { get; }

    public DeleteMovieCommand(Guid movieId)
    {
        MovieId = movieId;
    }
}
