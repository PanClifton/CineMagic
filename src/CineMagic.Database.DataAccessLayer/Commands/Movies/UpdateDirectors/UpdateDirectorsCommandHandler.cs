using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.UpdateDirectors
{
    public class UpdateDirectorsCommandHandler : IRequestHandler<UpdateDirectorsCommand>
    {
        public Task Handle(UpdateDirectorsCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
