namespace CineMagic.Models.DataTransferObjects;

public sealed record MovieDto : DataTransferObject
{
    public string Title { get; }
    public string Description { get; }
    public string Year { get; }
    public int Rating { get; }
    public int AgeRating { get; set; }
    public IEnumerable<GenreDto> Genres { get; } = Enumerable.Empty<GenreDto>();

    public MovieDto(Guid id, string title, string description, string year, int rating) : base(id)
    {
        Title = title;
        Description = description;
        Year = year;
        Rating = rating;
    }

    public MovieDto(Guid id, string title, string description, string year, int rating, IEnumerable<GenreDto> genres, int ageRating) : this(id, title, description, year, rating)
    { 
        Genres = genres;
        AgeRating = ageRating;
    }
}
