using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, Result<Unit>>
    {
        public async Task<Result<Unit>> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
        {            
            return Result.Ok();
        }
    }
}
