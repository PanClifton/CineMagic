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
    public int Rating { get; }

    public CreateMovieApiRequestBody(string title, string description, string year, int rating)
    {
        Title = title;
        Description = description;
        Year = year;
        Rating = rating;
    }

    public static implicit operator MovieDto(CreateMovieApiRequestBody createMovieApiRequestBody)
    {
        return new(createMovieApiRequestBody.Title,
            createMovieApiRequestBody.Description,
            createMovieApiRequestBody.Year,
            createMovieApiRequestBody.Rating,
            new List<GenreDto>(), 
            Guid.NewGuid());
    }
}


