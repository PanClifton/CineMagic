using CineMagic.Database.DataAccessLayer.Requests;
using FluentResults;
using MediatR;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using AutoMapper;

namespace CineMagic.Database.DataAccessLayer
{
    public sealed class DataRequestDispatcher : IDataRequestDispatcher
    {
        private readonly IMediator _mediator;
        private readonly IMapper _mapper;

        public DataRequestDispatcher(IMediator mediator, IMapper mapper)
        {
            _mediator = mediator;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<DTO>>> ProcessAsync<TEntity, DTO>(IQueryRequest<Result<IEnumerable<TEntity>>> request, CancellationToken cancellationToken)
                    where TEntity : Entity
                    where DTO : DataTransferObject
        {
            var response = await _mediator.Send(request, cancellationToken);
            var mappedResult = response.Value.Select(_mapper.Map<DTO>);
            return Result.Ok(mappedResult);
        }

        public async Task<Result<DTO>> ProcessAsync<TEntity, DTO>(IQueryRequest<Result<TEntity>> request, CancellationToken cancellationToken) 
                    where TEntity : Entity
                    where DTO : DataTransferObject
        {
            var responseResult = await _mediator.Send(request, cancellationToken);            
            if (responseResult.IsFailed)
            {
                return Result.Fail(responseResult.Errors);
            }

            var mappedResult = _mapper.Map<DTO>(responseResult.ValueOrDefault);
            return Result.Ok(mappedResult);
        }

        public async Task<Result<Unit>> ProcessAsync(ICommandRequest request, CancellationToken cancellationToken) 
        {
           return await _mediator.Send(request, cancellationToken); 
        }

        public async Task<Result<TResult>> ProcessAsync<TResult>(IQueryRequest<Result<TResult>> request, CancellationToken cancellationToken)
        {
           return await _mediator.Send(request, cancellationToken);
        }
    }
}
