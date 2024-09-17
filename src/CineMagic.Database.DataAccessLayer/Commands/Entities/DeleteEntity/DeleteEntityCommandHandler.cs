using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Entities.DeleteEntity
{
    public sealed class DeleteEntityCommandHandler<TEntity> : IRequestHandler<DeleteEntityCommand<TEntity>, Result<Unit>> where TEntity : Entity
    {   
        private readonly IRepository<TEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteEntityCommandHandler(IRepository<TEntity> repository, IUnitOfWork unitOfWork)
        {          
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(DeleteEntityCommand<TEntity> request, CancellationToken cancellationToken)
        {
            await _repository.RemoveAsync(request.EntityId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok(Unit.Value);
        }
    }
}
