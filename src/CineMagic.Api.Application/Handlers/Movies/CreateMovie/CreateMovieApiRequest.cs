using CineMagic.Models.DataTransferObjects;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

internal class CreateMovieApiRequest : IApiRequest<Unit>
{
    public MovieDto MovieToCreate { get; }

    public CreateMovieApiRequest(MovieDto movieToCreate)
    {
        MovieToCreate = movieToCreate;
    }
}
