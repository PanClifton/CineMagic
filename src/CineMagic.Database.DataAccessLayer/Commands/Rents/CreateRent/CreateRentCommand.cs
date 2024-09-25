using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent
{
    public record CreateRentCommand : ICommandRequest
    {
        public Guid UserId { get; }

        public Guid[] RentedMovieIds { get; }

        public CreateRentCommand(Guid userId, params Guid[] rentedMovieIds)
        {
            UserId = userId;
            RentedMovieIds = rentedMovieIds;
        }
    }
}
