using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Movies.CreateMovie
{
    internal sealed class CreateMovieApiRequestHandler : IRequestHandler<CreateMovieApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public CreateMovieApiRequestHandler(IDataRequestDispatcher dataRequestDispatcher)
        {
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<Unit>> Handle(CreateMovieApiRequest request, CancellationToken cancellationToken)
        {
            var command = new CreateMovieCommand(request.MovieToCreate);

            return await _dataRequestDispatcher.ProcessAsync(command, cancellationToken);
        }
    }
}
