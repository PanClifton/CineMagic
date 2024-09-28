using CineMagic.Api.Application.Validators;
using EnsureThat;
using MediatR;
using System.ComponentModel.DataAnnotations;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent;

public sealed record CreateRentRequest : IApiRequest<Unit>, IApiValidatableRequest
{  
    public DateTime RentedTo { get; }
  
    public Guid[] MoviesToRentIds { get; }

    public CreateRentRequest(CreateRentRequestBody body)
    {
        Ensure.Any.IsNotNull(body.RentedTo);

        RentedTo = (DateTime)body.RentedTo;
        MoviesToRentIds = body.MoviesToRentIds;
    }
}

public sealed record CreateRentRequestBody
{
    [Required]
    public DateTime? RentedTo { get; }

    [MinLength(1)]
    public Guid[] MoviesToRentIds { get; }

    public CreateRentRequestBody(DateTime? rentedTo, Guid[] moviesToRentIds)
    {
        RentedTo = rentedTo;
        MoviesToRentIds = moviesToRentIds;        
    }
}
