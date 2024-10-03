namespace CineMagic.Models.DataTransferObjects
{
    public record RentDto : DataTransferObject
    {
        public UserDto RentedBy { get; } = default!;

        public DateTime RentedOn { get;  }

        public DateTime RentedTo { get;  }

        public bool IsOpen { get; }

        public virtual IEnumerable<RentItemDto> RentedItems { get; }

        public RentDto(UserDto rentedBy, DateTime rentedOn, DateTime rentedTo, bool isOpen, ICollection<RentItemDto> rentedItems, Guid Id) : base(Id)
        {
            RentedBy = rentedBy;
            RentedOn = rentedOn;
            RentedTo = rentedTo;
            IsOpen = isOpen;
            RentedItems = rentedItems;
        }
    }
}
