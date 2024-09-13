using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class CreateMovieApiRequestHandler : IRequestHandler<CreateMovieApiRequest, Result<Unit>>
    {
        public Task<Result<Unit>> Handle(CreateMovieApiRequest request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
