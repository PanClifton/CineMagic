using MediatR;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent;

public record class CreateRentRequest : IApiRequest<Unit>
{
    public CreateRentRequestBody Body { get;}

    public CreateRentRequest(CreateRentRequestBody body)
    {
        Body = body;
    }
}

public record CreateRentRequestBody
{
    public Guid[] MoviesToRentIds { get; }

    public CreateRentRequestBody(Guid[] moviesToRentIds)
    {
        MoviesToRentIds = moviesToRentIds;
    }
}
