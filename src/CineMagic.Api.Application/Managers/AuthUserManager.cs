using CineMagic.Common.StrongTypes.Extensions;
using CineMagic.Database.Auth.Models;
using CineMagic.Database.DataAccessLayer;
using CineMagic.Database.DataAccessLayer.Queries.Users.GetUserByEmail;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using EnsureThat;
using FluentResults;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Application.Managers
{
    internal sealed class AuthUserManager : IAuthUserManager
    {
        const string CACHED_USER_KEY = "CACHED_USER_KEY";

        private readonly UserManager<AuthUser> _userManager;
        private readonly HttpContext _httpContext;
        private readonly IDataRequestDispatcher _dataRequestDispatcher;

        public AuthUserManager(UserManager<AuthUser> userManager, IHttpContextAccessor httpContextAccessor, IDataRequestDispatcher dataRequestDispatcher)
        {
            Ensure.Any.IsNotNull(httpContextAccessor.HttpContext);

            _userManager = userManager;
            _httpContext = httpContextAccessor.HttpContext;
            _dataRequestDispatcher = dataRequestDispatcher;
        }

        public async Task<Result<IdentityResult>> CreateAsync(AuthUser user, string password)
        {
            var identityResult = await _userManager.CreateAsync(user, password);

            return Result.Ok(identityResult);
        }

        public async Task<Result<UserDto>> GetCurrentlyLoggedUser()
        {
            var userInHttpContextReturn = GetUserFromHttpContext();
            if (userInHttpContextReturn.IsSuccess) 
            {
                return userInHttpContextReturn;
            }
            var user = _httpContext.User;
            if (user is null)
            {
                return Result.Fail("Can not extract user from 'HttpContext'")
                        .WithErrorCode(CinerrorCode.NotFound);
            }

            var authUser = await _userManager.GetUserAsync(user);
            if (authUser is null)
            {
                return Result.Fail("Can not extract auth user by ClaimPrincipal")
                        .WithErrorCode(CinerrorCode.NotFound);
            }

            var getUserByEmailQuery = new GetUserByEmailQuery(authUser.Email.ToEmail());
            var userResult = await _dataRequestDispatcher.ProcessAsync<UserEntity, UserDto>(getUserByEmailQuery, CancellationToken.None);
            _httpContext.Items[CACHED_USER_KEY] = userResult.Value;
            return userResult;
        }

        private Result<UserDto> GetUserFromHttpContext()
        {
            if (!_httpContext.Items.TryGetValue(CACHED_USER_KEY, out object? cachedUser))
            {
                return Result.Fail("User not in cache.");
            }

            if (cachedUser is null)
            {
                return Result.Fail("User is null.");
            }

            return Result.Ok((UserDto)cachedUser);
        }
    }
}
