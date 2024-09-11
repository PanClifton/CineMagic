using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.UpdateDirectors
{
    public class UpdateDirectorsCommandHandler : IRequestHandler<UpdateDirectorsCommand, Result<Unit>>
    {
        public async Task<Result<Unit>> Handle(UpdateDirectorsCommand request, CancellationToken cancellationToken)
        {            
            return Result.Ok();
        }
    }
}
