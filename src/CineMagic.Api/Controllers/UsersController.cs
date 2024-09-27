using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Api.Application.Handlers.Genres.CreateGenre;
using CineMagic.Api.Application.Handlers.Genres.GetAllGenres;
using CineMagic.Api.Application.Handlers.Users.RegisterUser;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Controllers
{
    [Route("api/users")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IApiRequestDispatcher _apiRequestDispatcher;

        public UsersController(IApiRequestDispatcher apiRequestDispatcher)
        {
            _apiRequestDispatcher = apiRequestDispatcher;
        }

       
        [HttpPost]
        [AllowAnonymous]
        [Route("register")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> RegisterAsync([FromBody] RegisterUserRequestBody body, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(new RegisterUserRequest(body), cancellationToken);
    }
}
