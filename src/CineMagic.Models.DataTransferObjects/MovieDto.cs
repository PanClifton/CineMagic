namespace CineMagic.Models.DataTransferObjects;

public record MovieDto : DataTransferObject
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string Year { get; set; }

    public string Genre { get; set; }
    public int Rating { get; set; }

    public MovieDto(Guid id, string title, string description, string year, string genre, int rating) : base(id)
    {
        Title = title;
        Description = description;
        Year = year;
        Genre = genre;
        Rating = rating;
    }  
}
