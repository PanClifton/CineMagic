using CineMagic.Common.StrongTypes;

namespace CineMagic.Models.DataTransferObjects;

public sealed record UserDto : DataTransferObject
{
    public string FirstName { get; }
    public string LastName { get; }
    public Email Email { get; }
    public DateOfBirth DateOfBirth { get; }
    public IEnumerable<RentDto> Rents { get; } = Enumerable.Empty<RentDto>();

    public UserDto(Guid id, string firstName, string lastName, Email email, DateOfBirth dateOfBirth, IEnumerable<RentDto> rents) :this(id, firstName, lastName, email, dateOfBirth)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
        Rents = rents;
    }

    public UserDto(Guid id, string firstName, string lastName, Email email, DateOfBirth dateOfBirth) : base(id)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        DateOfBirth = dateOfBirth;
    }
}
