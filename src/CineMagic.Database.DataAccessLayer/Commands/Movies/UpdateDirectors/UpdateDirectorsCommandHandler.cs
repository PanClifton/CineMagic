using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.UpdateDirectors
{
    public class UpdateDirectorsCommandHandler : IRequestHandler<UpdateDirectorsCommand, Result>
    {
        public async Task<Result> Handle(UpdateDirectorsCommand request, CancellationToken cancellationToken)
        {            
            return Result.Ok();
        }
    }
}
