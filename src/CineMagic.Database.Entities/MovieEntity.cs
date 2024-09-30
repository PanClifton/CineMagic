using System.ComponentModel.DataAnnotations.Schema;


namespace CineMagic.Database.Entities
{
    [Table("Movie")]
    public class MovieEntity : TimestampEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Year { get; set; }

        public virtual List<GenreEntity> Genres { get; set; } = [];

        public int Rating { get; set; }
        public int AgeRating { get; set; }
    }
}
