using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed record CreateMovieCommand : ICommandRequest
    {
        public MovieDto MovieToCreate { get; }

        public CreateMovieCommand(MovieDto movieToCreate)
        {
            MovieToCreate = movieToCreate;
        }
    }
}
