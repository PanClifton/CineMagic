using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Users.CreateUser
{
    public sealed class CreateGenreCommandHandler : IRequestHandler<CreateUserCommand, Result<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IRepository<UserEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateGenreCommandHandler(IMapper mapper, IRepository<UserEntity> repository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.Where(x => x.Email.Value == request.UserToCreate.Email.Value).FirstOrDefaultAsync(cancellationToken);
            if (entity is not null)
            {
                return Result
                    .Fail($"User with email '{request.UserToCreate.Email}' already exists.")
                    .WithErrorCode(CinerrorCode.Conflict);
            }

            var userEntity = _mapper.Map<UserEntity>(request.UserToCreate);
            await _repository.AddAsync(userEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok(Unit.Value);
        }
    }
}
