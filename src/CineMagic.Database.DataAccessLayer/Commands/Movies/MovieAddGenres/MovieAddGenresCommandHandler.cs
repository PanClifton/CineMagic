using AutoMapper;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using FluentResults;
using MediatR;

namespace CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie
{
    public sealed class MovieAddGenresCommandHandler : IRequestHandler<MovieAddGenresCommand, Result<Unit>>
    { 
        private readonly IRepository<MovieEntity> _repository;
        private readonly IUnitOfWork _unitOfWork;

        public MovieAddGenresCommandHandler(IRepository<MovieEntity> repository, IUnitOfWork unitOfWork)
        {      
            _repository = repository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(MovieAddGenresCommand request, CancellationToken cancellationToken)
        {
            await _unitOfWork.SaveChangesAsync(cancellationToken);
      
            return Result.Ok(Unit.Value);
        }
    }
}
