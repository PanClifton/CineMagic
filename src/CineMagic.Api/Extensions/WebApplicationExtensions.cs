using CineMagic.Database.Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Extensions
{
    internal static class WebApplicationExtensions
    {
        internal static void AddIdentityEndpoints(this WebApplication appBuilder)
        {
            appBuilder.MapGroup("identity").MapIdentityApi<User>().WithTags("Identity");

            appBuilder.MapPost("identity/logout", async (SignInManager<User> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Ok(new { message = "Logged out successfully" });
            }).WithTags("Identity");
        }
    }
}
