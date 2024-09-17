using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class DeleteMovieApiRequest : IApiRequest<Unit>
{
    public Guid MovieId { get; }
    public DeleteMovieApiRequest(Guid movieId)
    {
        MovieId = movieId;
    }

    public static implicit operator DeleteEntityCommand<MovieEntity>(DeleteMovieApiRequest deleteMovieApiRequest)
    {
        return new(deleteMovieApiRequest.MovieId);
    }
}



