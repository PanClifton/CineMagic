namespace CineMagic.Models.DataTransferObjects;

public sealed record MovieDto : DataTransferObject
{
    public string Title { get; }
    public string Description { get;  }
    public string Year { get; }
    public int Rating { get; }  
    public List<GenreDto> Genres { get; }

    public MovieDto(string title, string description, string year, int rating, List<GenreDto> genres, Guid id) : base(id)
    {
        Title = title;
        Description = description;
        Year = year;
        Rating = rating;
        Genres = genres;
    }
}
