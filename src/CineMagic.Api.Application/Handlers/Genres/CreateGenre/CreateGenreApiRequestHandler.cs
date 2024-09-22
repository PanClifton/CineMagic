using CineMagic.Database.DataAccessLayer;
using FluentResults;
using MediatR;

namespace CineMagic.Api.Application.Handlers.Genres.CreateGenre
{
    public class CreateGenreApiRequestHandler : IRequestHandler<CreateGenreApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public CreateGenreApiRequestHandler(IDataRequestDispatcher dataRequestDispatcher)
        {
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<Unit>> Handle(CreateGenreApiRequest request, CancellationToken cancellationToken)
        {
            return await _dataRequestDispatcher.ProcessAsync(request, cancellationToken);
        }
    }
}
