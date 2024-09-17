using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Models.DataTransferObjects;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class MovieAddGenresApiRequest : IApiRequest<Unit>
{
    public Guid MovieId { get; }
    public MovieAddGenresApiRequestBody Body { get; }

    public MovieAddGenresApiRequest(Guid movieId, MovieAddGenresApiRequestBody Body)
    {
        this.Body = Body;
        MovieId = movieId;
    }

    public static implicit operator MovieAddGenresCommand(MovieAddGenresApiRequest movieAddGenresApiRequest)
    {
        return new(movieAddGenresApiRequest.MovieId, movieAddGenresApiRequest.Body.GenreIds);
    }
}

public class MovieAddGenresApiRequestBody
{
    public Guid[] GenreIds { get; }

    public MovieAddGenresApiRequestBody(Guid[] genreIds)
    {
        GenreIds = genreIds;
    }
}


