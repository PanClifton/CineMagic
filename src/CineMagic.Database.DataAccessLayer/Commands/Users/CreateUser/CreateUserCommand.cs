using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer.Commands.Users.CreateUser;

public sealed record CreateUserCommand : ICommandRequest
{
    public UserDto UserToCreate { get; }

    private CreateUserCommand(string firstName, string lastName, Email email)
    {
        UserToCreate = new UserDto(Guid.NewGuid(), firstName, lastName, email);
    }

    public static CreateUserCommand Create(string firstName, string lastName, Email email)
    {
        return new CreateUserCommand(firstName, lastName, email);
    }
}
