using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.Error.Extensions;
using CineMagic.Models.Error;
using FluentResults;
using MediatR;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;

namespace CineMagic.Database.DataAccessLayer
{
    public class DataRequestDispatcher : IDataRequestDispatcher
    {
        private readonly IMediator _mediator;

        public DataRequestDispatcher(IMediator mediator)
        {
            _mediator = mediator;
        }

        public async Task<Result> ProcessAsync<TEntity>(QueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken) where TEntity : Entity
        {
            var response = await _mediator.Send(request, cancellationToken);
            return Result.Ok();
        }

        public async Task<Result<DTO>> ProcessAsync<TEntity, DTO>(QueryRequest<Result<TEntity>> request, CancellationToken cancellationToken) 
            where TEntity : Entity
            where DTO : DataTransferObject
        {
            var response = await _mediator.Send(request, cancellationToken);
            return Result.Ok();
        }
    }
}
