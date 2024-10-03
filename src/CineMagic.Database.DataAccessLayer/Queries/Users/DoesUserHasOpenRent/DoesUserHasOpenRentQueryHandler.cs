using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Users.DoesUserHasOpenRent
{
    public class DoesUserHasOpenRentQueryHandler : IRequestHandler<DoesUserHasOpenRentQuery, Result<bool>>
    {
        private readonly IRepository<UserEntity> _userRepository;

        public DoesUserHasOpenRentQueryHandler(IRepository<UserEntity> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<bool>> Handle(DoesUserHasOpenRentQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository
                                    .Where(u => u.Email.Value == request.Email.Value && 
                                           u.Rents.Any(r => r.IsOpen))
                                    .FirstOrDefaultAsync(cancellationToken);

            if (user is null)
            {
                return Result.Ok(false);                           
            }

            return Result.Ok(true);
        }
    }
}
