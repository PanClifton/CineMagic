using CineMagic.Database.Auth.Models;
using CineMagic.Models.DataTransferObjects;
using FluentResults;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Application.Managers
{
    public interface IAuthUserManager
    {
        Task<Result<UserDto>> GetCurrentlyLoggedUser();

        Task<Result<IdentityResult>> CreateAsync(AuthUser user, string password);
    }
}
