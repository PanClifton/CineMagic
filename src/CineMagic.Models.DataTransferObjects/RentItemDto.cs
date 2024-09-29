namespace CineMagic.Models.DataTransferObjects
{
    public record RentItemDto : DataTransferObject
    {
        public MovieDto Movie { get; }

        public RentItemDto(MovieDto movie, Guid Id) : base(Id)
        {
            Movie = movie;
        }
    }
}
