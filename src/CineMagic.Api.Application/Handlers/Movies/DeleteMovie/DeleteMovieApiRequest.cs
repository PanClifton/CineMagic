using CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity;
using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Database.Entities;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie;

public class DeleteMovieApiRequest : IApiRequest<Unit>
{
    public ICommandRequest DeleteCommand { get; } 

    private DeleteMovieApiRequest(ICommandRequest deleteCommand)
    {
        DeleteCommand = deleteCommand;
    }   
    
    public static DeleteMovieApiRequest CreateDeleteMovie(Guid movieId) => new DeleteMovieApiRequest(new DeleteEntityCommand<MovieEntity>(movieId));

   
}
