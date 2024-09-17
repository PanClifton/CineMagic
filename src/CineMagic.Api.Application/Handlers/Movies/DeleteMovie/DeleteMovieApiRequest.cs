using CineMagic.Models.DataTransferObjects;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class DeleteMovieApiRequest : IApiRequest<Unit>
{
    public Guid MovieId { get; }

    public DeleteMovieApiRequest(Guid movieId)
    {
        MovieId = movieId;
    }
}



