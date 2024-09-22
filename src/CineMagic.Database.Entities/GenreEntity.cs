namespace CineMagic.Database.Entities;

public class GenreEntity : Entity, ICachableEntity
{
    public string Genre { get; set; }

    public List<MovieEntity> Movies { get; } = [];
}
