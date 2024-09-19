using CineMagic.Database.DataAccessLayer;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Entites.DeleteEntity
{
    internal sealed class DeleteEntityApiRequestHandler : IRequestHandler<DeleteEntityApiRequest, Result<Unit>>
    {
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        private readonly ILogger<DeleteEntityApiRequestHandler> _logger;

        public DeleteEntityApiRequestHandler(ILogger<DeleteEntityApiRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<Unit>> Handle(DeleteEntityApiRequest request, CancellationToken cancellationToken)
        {
            _logger.LogDebug($"Deleting '{request.EntityToBeDeleted}'.");
            return await _dataRequestDispatcher.ProcessAsync(request.DeleteCommand, cancellationToken);
        }
    }
}
