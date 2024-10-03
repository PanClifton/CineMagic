namespace CineMagic.Database.Entities
{
    public class RentEntity : TimestampEntity
    {
        public UserEntity RentedBy { get; set; } = default!;

        public DateTime RentedOn { get; set; }
        
        public DateTime RentedTo { get; set; }

        public bool IsOpen { get; set; }

        public virtual ICollection<RentItemEntity> RentedItems { get; set; } = new List<RentItemEntity>();
    }
}
