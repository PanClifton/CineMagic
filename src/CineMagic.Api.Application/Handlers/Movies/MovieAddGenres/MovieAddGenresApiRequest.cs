using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class MovieAddGenresApiRequest : IApiRequest<Unit>
{
    public Guid MovieId { get; }
    public MovieAddGenresApiRequestBody Body { get; }

    public MovieAddGenresApiRequest(Guid movieId, MovieAddGenresApiRequestBody body)
    {
        Body = body;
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