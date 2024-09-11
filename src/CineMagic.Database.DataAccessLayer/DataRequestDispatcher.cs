using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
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

        public async Task<Result> ProcessAsync<TResponse>(DataRequest<TResponse> request, CancellationToken cancellationToken)
        {
            var response = await _mediator.Send(request, cancellationToken);

            if (response is not Result result)
            {
                return Result.Fail("test").WithErrorCode(CinerrorCode.InternalError);
            }

            return result;
        }
    }
}
