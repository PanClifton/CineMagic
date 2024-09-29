using CineMagic.Common.StrongTypes;

namespace CineMagic.Database.Entities
{
    public class UserEntity : TimestampEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public Email Email { get; set; }
        public DateTime DateOfBirth { get; set; }
        public virtual ICollection<RentEntity> Rents { get; set; } = new List<RentEntity>();
    }
}
