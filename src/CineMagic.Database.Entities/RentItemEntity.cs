namespace CineMagic.Database.Entities
{
    public class RentItemEntity : TimestampEntity
    {
        public MovieEntity Movie { get; set; } = null!;
    }
}
