using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Database.UnitOfWork;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent
{
    public class CreateRentCommandHandler : IRequestHandler<CreateRentCommand, Result<Unit>>
    {
        private readonly IRepository<UserEntity> _userRepository;
        private readonly IRepository<MovieEntity> _movieRepository;
        private readonly IRepository<RentEntity> _rentRepository;

        private readonly IUnitOfWork _unitOfWork;

        public CreateRentCommandHandler(IRepository<UserEntity> userRepository, IRepository<MovieEntity> movieRepository, IRepository<RentEntity> rentRepository, IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _movieRepository = movieRepository;
            _rentRepository = rentRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Unit>> Handle(CreateRentCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.FirstOrDefaultAsync(request.UserId, cancellationToken);
            if (user is null)
            {
                return Result
                        .Fail("User not found")
                        .WithErrorCode(CinerrorCode.NotFound);
            }

            var moviesToRent = await _movieRepository.Where(movie => request.RentedMovieIds.Contains(movie.Id)).ToListAsync();

            var rentedItems = moviesToRent.Select(movie => new RentItemEntity()
            {
                Movie = movie,
            }).ToList();

            var rent = new RentEntity()
            {
                IsOpen = true,
                RentedBy = user,
                RentedOn = DateTime.UtcNow,
                RentedTo = request.RentedTo,
                RentedItems = rentedItems
            };

            await _rentRepository.AddAsync(rent, cancellationToken);
            return await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}
