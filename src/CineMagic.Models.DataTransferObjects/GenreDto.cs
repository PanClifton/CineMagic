using Newtonsoft.Json;

namespace CineMagic.Models.DataTransferObjects
{
    public record class GenreDto : DataTransferObject
    {
        public string Genre { get; }

        [JsonConstructor]
        public GenreDto(string genre, Guid Id) : base(Id)
        {
            Genre = genre;
        }

        public GenreDto(string genre) : this(genre, Guid.NewGuid())
        {
          
        }
    }
}
