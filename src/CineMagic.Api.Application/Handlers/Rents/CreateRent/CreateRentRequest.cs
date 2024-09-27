using MediatR;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public record class CreateRentRequest : IApiRequest<Unit>
    {

    }
}
