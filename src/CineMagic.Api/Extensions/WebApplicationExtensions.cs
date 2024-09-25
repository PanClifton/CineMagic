using CineMagic.Database.Identity.Models;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Extensions
{
    internal static class WebApplicationExtensions
    {
        const string IDENTITY_TAG = "Auth";

        internal static void AddIdentityEndpoints(this WebApplication appBuilder)
        {
            appBuilder.MapGroup(IDENTITY_TAG.ToLower()).MapIdentityApi<User>().WithTags(IDENTITY_TAG);

            appBuilder.MapPost($"{IDENTITY_TAG.ToLower()}/logout", async (SignInManager<User> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Ok(new { message = "Logged out successfully" });
            }).RequireAuthorization()
            .WithTags(IDENTITY_TAG);
        }
    }
}
