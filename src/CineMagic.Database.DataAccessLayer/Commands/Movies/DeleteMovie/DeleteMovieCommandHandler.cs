using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed class DeleteMovieCommandHandler : IRequestHandler<DeleteMovieCommand, Result<Unit>>
    {
        private readonly IMapper _mapper;
        private readonly IRepository<MovieEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteMovieCommandHandler(IMapper mapper, IRepository<MovieEntity> repository, IUnitOfWork unitOfWork)
        {
            _mapper = mapper;
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(DeleteMovieCommand request, CancellationToken cancellationToken)
        {
     
            await _repository.RemoveAsync(request.MovieId);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
      
            return Result.Ok(Unit.Value);
        }
    }
}
