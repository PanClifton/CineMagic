using CineMagic.Database.Context;
using CineMagic.Database.Entities;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Commands.Rents.CreateRent
{
    public class CreateRentCommandHandler : IRequestHandler<CreateRentCommand, Result<Unit>>
    {
        private readonly CineMagicContext _context;

        public CreateRentCommandHandler(CineMagicContext context)
        {
            _context = context;
        }

        public async Task<Result<Unit>> Handle(CreateRentCommand request, CancellationToken cancellationToken)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == request.UserId);
            if (user is null)
            {
                return Result
                        .Fail("User not found")
                        .WithErrorCode(CinerrorCode.NotFound);
            }


            var rentedItem = new List<RentItemEntity>();

            foreach (var movieId in request.RentedMovieIds)
            {
                var movie = await _context.Movies
                            .FirstOrDefaultAsync(m => m.Id == movieId, cancellationToken);

                if (movie is null)
                {
                    return Result
                            .Fail("Movie not found")
                            .WithErrorCode(CinerrorCode.NotFound);
                }

                var rentItem = new RentItemEntity()
                {
                    Movie = movie,
                };
                rentedItem.Add(rentItem);
            }

            var rent = new RentEntity()
            {
                RentedBy = user,
                RentedOn = DateTime.UtcNow,
                RentedItems = rentedItem
            };

            await _context.Rents.AddAsync(rent);
            await _context.SaveChangesAsync();

            return Result.Ok(Unit.Value);
        }
    }
}
