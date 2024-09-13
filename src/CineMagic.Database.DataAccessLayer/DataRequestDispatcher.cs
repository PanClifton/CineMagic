using CineMagic.Database.DataAccessLayer.Requests;
using CineMagic.Models.Error.Extensions;
using CineMagic.Models.Error;
using FluentResults;
using MediatR;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using AutoMapper;

namespace CineMagic.Database.DataAccessLayer
{
    public class DataRequestDispatcher : IDataRequestDispatcher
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
            var mappedResult = response.Value.Select(entity =>  _mapper.Map<DTO>(entity));
            return Result.Ok(mappedResult);
        }

        public async Task<Result<DTO>> ProcessAsync<TEntity, DTO>(IQueryRequest<Result<TEntity>> request, CancellationToken cancellationToken) 
                    where TEntity : Entity
                    where DTO : DataTransferObject
        {
            var response = await _mediator.Send(request, cancellationToken);

            if (response.ValueOrDefault is null)
            {
                return Result.Fail("Entity not found").WithErrorCode(CinerrorCode.NotFound);
            }

            var mappedResult = _mapper.Map<DTO>(response.ValueOrDefault);
            return Result.Ok(mappedResult);
        }

        public async Task<Result<Unit>> ProcessAsync(ICommandRequest request, CancellationToken cancellationToken) 
        {
           return await _mediator.Send(request, cancellationToken); 
        }
    }
}
