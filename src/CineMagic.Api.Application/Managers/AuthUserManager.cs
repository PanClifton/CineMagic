using CineMagic.Database.Auth.Models;
using CineMagic.Models.Error;
using CineMagic.Models.Error.Extensions;
using FluentResults;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Application.Managers
{
    internal sealed class AuthUserManager : IAuthUserManager
    {
        private readonly UserManager<AuthUser> _userManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthUserManager(UserManager<AuthUser> userManager, IHttpContextAccessor httpContextAccessor)
        {
            _userManager = userManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<IdentityResult>> CreateAsync(AuthUser user, string password)
        {
            var identityResult = await _userManager.CreateAsync(user, password);

            return Result.Ok(identityResult);
        }

        public async Task<Result<AuthUser>> GetCurrentlyLoggedUser()
        {
            var user = _httpContextAccessor.HttpContext?.User;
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

            return Result.Ok(authUser);
        }
    }
}
