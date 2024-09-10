namespace CineMagic.Models.DataTransferObjects;

public record MovieDto : DataTransferObject
{
    public MovieDto(Guid Id) : base(Id)
    {
    }
}
