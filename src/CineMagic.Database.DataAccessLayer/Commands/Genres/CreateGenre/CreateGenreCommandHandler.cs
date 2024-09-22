using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Genres.CreateGenre
{
    public sealed class CreateGenreCommandHandler : IRequestHandler<CreateGenreCommand, Result<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IRepository<GenreEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateGenreCommandHandler(IMapper mapper, IRepository<GenreEntity> repository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(CreateGenreCommand request, CancellationToken cancellationToken)
        {
            var entity = await _repository.Where(x => x.Genre == request.GenreToCreate.Genre).FirstOrDefaultAsync(cancellationToken);

            if (entity is not null)
            {
                return Result
                    .Fail($"Genre with value '{request.GenreToCreate.Genre}' already exists.")
                    .WithErrorCode(CinerrorCode.Conflict);
            }

            var movieEntity = _mapper.Map<GenreEntity>(request.GenreToCreate);
            await _repository.InsertAsync(movieEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return Result.Ok(Unit.Value);
        }
    }
}
