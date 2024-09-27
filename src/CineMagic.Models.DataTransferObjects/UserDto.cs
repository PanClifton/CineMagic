using CineMagic.Common.StrongTypes;

namespace CineMagic.Models.DataTransferObjects;

public sealed record UserDto : DataTransferObject
{
    public string FirstName { get; }
    public string LastName { get; }
    public Email Email { get; }

    public UserDto(Guid id, string firstName, string lastName, Email email) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
    }
}
