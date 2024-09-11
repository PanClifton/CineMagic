using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public record UpdateDirectorsCommand : CommandRequest
    {
        public Guid MovieId { get; }
        public Guid[] DirectorsId { get; }

        public UpdateDirectorsCommand(Guid movieId, Guid[] directorsId)
        {
            MovieId = movieId;
            DirectorsId = directorsId;            
        }
    }
}
