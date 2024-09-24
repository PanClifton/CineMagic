namespace CineMagic.Database.Entities
{
    public abstract class TimestampEntity : Entity
    {      
        public DateTime CreatedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }    
    }
}
