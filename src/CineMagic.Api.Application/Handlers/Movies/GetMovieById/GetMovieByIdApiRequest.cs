using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class GetMovieByIdApiRequest : IApiRequest<MovieDto>
{
    public Guid MovieId { get; }   

    public GetMovieByIdApiRequest(Guid movieId)
    { 
        MovieId = movieId;
    }

    public static implicit operator GetMovieByIdQuery(GetMovieByIdApiRequest movieAddGenresApiRequest)
    {
        return new(movieAddGenresApiRequest.MovieId);
    }
}

