using MediatR;
using System.ComponentModel.DataAnnotations;

namespace CineMagic.Api.Application.Handlers.Users.RegisterUser;

public record RegisterUserRequest : IApiRequest<Unit>
{
    // todo remove body
    public RegisterUserRequestBody Body { get; }

    public RegisterUserRequest(RegisterUserRequestBody body)
    {
        Body = body;
    }
}

public record RegisterUserRequestBody
{
    public string FirstName { get; }
    public string LastName { get; }
    public DateTime DateOfBirth { get; }
    [EmailAddress]
    public string Email { get; }
    public string Password { get; }

    public RegisterUserRequestBody(string firstName, string lastName, DateTime dateOfBirth, string email, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        Email = email;
        Password = password;      
    }
}
