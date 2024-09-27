using CineMagic.Database.DataAccessLayer;
using FluentResults;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CineMagic.Api.Application.Handlers.Rents.CreateRent
{
    public class CreateRentRequestHandler : IRequestHandler<CreateRentRequest, Result<Unit>>
    {
        private readonly ILogger<CreateRentRequestHandler> _logger;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public CreateRentRequestHandler(ILogger<CreateRentRequestHandler> logger, IDataRequestDispatcher dataRequestDispatcher)
        {
            _logger = logger;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public Task<Result<Unit>> Handle(CreateRentRequest request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
