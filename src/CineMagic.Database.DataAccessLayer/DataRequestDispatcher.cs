using CineMagic.Database.DataAccessLayer.Requests;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer
{
    public class DataRequestDispatcher : IDataRequestDispatcher
    {
        private readonly IMediator _mediator;

        public DataRequestDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Result> ProcessAsync<TResponse>(DataRequest<TResponse> request, CancellationToken cancellationToken) where TResponse : Result
        {
            var response = await _mediator.Send(request, cancellationToken);

           

            return response;
        }
    }
}
