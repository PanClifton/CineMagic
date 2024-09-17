using CineMagic.Models.DataTransferObjects;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class CreateMovieApiRequest : IApiRequest<Unit>
{
    public CreateMovieApiRequestBody MovieToCreate { get; }

    public CreateMovieApiRequest(CreateMovieApiRequestBody movieToCreate)
    {
        MovieToCreate = movieToCreate;
    }
}

public class CreateMovieApiRequestBody
{
    public string Title { get; }

    public string Description { get; }

    public string Year { get; }

    public string Genre { get; }
    public int Rating { get; }

    public CreateMovieApiRequestBody(string title, string description, string year, string genre, int rating)
    {
        Title = title;
        Description = description;
        Year = year;
        Genre = genre;
        Rating = rating;
    }

    internal MovieDto ToMovieDto()
    {
        return new(Guid.NewGuid(), Title, Description, Year, Genre, Rating);
    }
}


