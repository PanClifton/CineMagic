using AutoMapper;
using CineMagic.Common.StrongTypes;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed class CreateMovieCommandHandler : IRequestHandler<CreateMovieCommand, Result<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IRepository<MovieEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateMovieCommandHandler(IMapper mapper, IRepository<MovieEntity> repository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(CreateMovieCommand request, CancellationToken cancellationToken)
        {
            var movieEntity = _mapper.Map<MovieEntity>(request.MovieToCreate);
            await _repository.InsertAsync(movieEntity, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
            return UnitResult.Instance;
        }
    }
}
