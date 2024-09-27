using CineMagic.Database.Auth.Models;
using FluentResults;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Application.Managers
{
    public interface IAuthUserManager
    {
        Task<Result<AuthUser>> GetCurrentlyLoggedUser();

        Task<Result<IdentityResult>> CreateAsync(AuthUser user, string password);
    }
}
