namespace CineMagic.Database.Entities;

public class GenreEntity : Entity
{
    public string Genre { get; set; }

    public List<MovieEntity> Movies { get; } = [];
}
