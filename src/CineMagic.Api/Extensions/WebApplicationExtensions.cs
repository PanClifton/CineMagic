using CineMagic.Database.Identity.Models;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Identity;

namespace CineMagic.Api.Extensions
{
    internal static class WebApplicationExtensions
    {
        const string IDENTITY_TAG = "Auth";

        internal static void AddIdentityEndpoints(this WebApplication appBuilder)
        {
            // appBuilder.MapGroup(IDENTITY_TAG.ToLower()).MapIdentityApi<User>().WithTags(IDENTITY_TAG);

            appBuilder.MapPost($"{IDENTITY_TAG.ToLower()}/logout", async (SignInManager<User> signInManager) =>
            {
                await signInManager.SignOutAsync();
                return Results.Ok(new { message = "Logged out successfully." });
            }).RequireAuthorization()
            .WithTags(IDENTITY_TAG);

            appBuilder.MapPost($"{IDENTITY_TAG.ToLower()}/login", async (SignInManager<User> signInManager, UserDto user) =>
            {
                //https://stackoverflow.com/questions/73546251/c-sharp-login-function-implemented-using-signinmanager
                var result = await signInManager.PasswordSignInAsync("bbaa@pl.com", "F@sola123", true, false);
                return Results.Ok(new { message = "Logged in successfully." });
            }).WithTags(IDENTITY_TAG);
        }
    }
}
