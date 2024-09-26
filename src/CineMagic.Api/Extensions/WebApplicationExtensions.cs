using CineMagic.Database.Auth.Models;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Extensions
{
    internal static class WebApplicationExtensions
    {
        const string IDENTITY_TAG = "Auth";

        internal static void AddIdentityEndpoints(this WebApplication appBuilder)
        {

            appBuilder.MapPost($"{IDENTITY_TAG.ToLower()}/login", async (SignInManager<AuthUser> signInManager, UserLoginDto user) =>
            {
                var result = await signInManager.PasswordSignInAsync(user.Email, user.Password, true, false);
                if (!result.Succeeded)
                {
                    return Results.BadRequest();
                }
                return Results.Ok(new { message = "Logged in successfully." });

            }).WithTags(IDENTITY_TAG);

            appBuilder.MapPost($"{IDENTITY_TAG.ToLower()}/logout", async (SignInManager<AuthUser> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Ok(new { message = "Logged out successfully." });
            }).RequireAuthorization()
            .WithTags(IDENTITY_TAG);
        }
    }
}
