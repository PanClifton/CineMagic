using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent
{
    public record CreateRentCommand : ICommandRequest
    {
        public Guid UserId { get; }
        public Guid[] RentedMovieIds { get; }
        public DateTime RentedTo { get; }

        public CreateRentCommand(Guid userId, Guid[] rentedMovieIds, DateTime rentedTo)
        {
            UserId = userId;
            RentedMovieIds = rentedMovieIds;
            RentedTo = rentedTo;
        }
    }
}
