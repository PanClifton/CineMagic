using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CineMagic.Database.DataAccessLayer.Requests;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.UpdateDirectors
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
