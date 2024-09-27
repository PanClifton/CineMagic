using CineMagic.Database.DataAccessLayer.Queries.Movie.GetMovieById;
using CineMagic.Database.Entities;
using CineMagic.Database.Repository;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace CineMagic.Database.DataAccessLayer.Queries.Users.GetUserByEmail
{
    public class GetUserByEmailQueryHandler : IRequestHandler<GetUserByEmailQuery, Result<UserEntity>>
    {
        private readonly IRepository<UserEntity> _userRepository;

        public GetUserByEmailQueryHandler(IRepository<UserEntity> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Result<UserEntity>> Handle(GetUserByEmailQuery request, CancellationToken cancellationToken)
        {
            var user = await _userRepository
                              .Where(m => m.Email.Value == request.Email.Value)                          
                              .FirstOrDefaultAsync();

            if (user is null)
            {
                return Result.Fail("User not found.")
                             .WithErrorCode(CinerrorCode.NotFound);
            }         

            return Result.Ok(user);
        }
    }
}
