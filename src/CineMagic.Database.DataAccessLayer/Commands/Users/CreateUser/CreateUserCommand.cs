using CineMagic.Common.StrongTypes;
using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.DataTransferObjects;
using System;

namespace CineMagic.Database.DataAccessLayer.Commands.Users.CreateUser;

public sealed record CreateUserCommand : ICommandRequest
{
    public UserDto UserToCreate { get; }

    private CreateUserCommand(string firstName, string lastName, DateOfBirth dateOfBirth, Email email)
    {
        UserToCreate = new UserDto(Guid.NewGuid(), firstName, lastName, email, dateOfBirth);
    }

    public static CreateUserCommand Create(string firstName, string lastName, DateOfBirth dateOfBirth, Email email)
    {
        return new CreateUserCommand(firstName, lastName, dateOfBirth, email);
    }
}
