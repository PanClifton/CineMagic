using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using FluentResults;
using MediatR;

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
            var movieEntity = _mapper.Map<GenreEntity>(request.GenreToCreate);
            await _repository.InsertAsync(movieEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
      
            return Result.Ok(Unit.Value);
        }
    }
}
