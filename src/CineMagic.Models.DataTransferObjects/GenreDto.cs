
namespace CineMagic.Models.DataTransferObjects
{
    public record class GenreDto : DataTransferObject
    {
        public string Genre { get; }

        public GenreDto(string genre, Guid Id) : base(Id)
        {
            Genre = genre;
        }
    }
}
