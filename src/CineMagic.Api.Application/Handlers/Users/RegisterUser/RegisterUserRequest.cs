using MediatR;

namespace CineMagic.Api.Application.Handlers.Users.RegisterUser;

public record RegisterUserRequest : IApiRequest<Unit>
{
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
    public string Email { get; }
    public string Password { get; }

    public RegisterUserRequestBody(string firstName, string lastName, string email, string password)
    {
        FirstName = firstName;
        LastName = lastName;
        Email = email;
        Password = password;
    }
}
