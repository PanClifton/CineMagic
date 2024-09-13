namespace CineMagic.Models.DataTransferObjects;

public sealed record MovieDto : DataTransferObject
{
    public string Title { get; }

    public string Description { get;  }

    public string Year { get; }

    public string Genre { get; }
    public int Rating { get; }

    public MovieDto(Guid id, string title, string description, string year, string genre, int rating) : base(id)
    {
        Title = title;
        Description = description;
        Year = year;
        Genre = genre;
        Rating = rating;
    }  
}
