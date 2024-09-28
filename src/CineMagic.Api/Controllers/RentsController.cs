using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Api.Application.Handlers.Genres.CreateGenre;
using CineMagic.Api.Application.Handlers.Genres.GetAllGenres;
using CineMagic.Api.Application.Handlers.Rents.CreateRent;
using CineMagic.Api.Application.Handlers.Users.RegisterUser;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Controllers
{
    [Route("api/rents")]
    [ApiController]
    public class RentsController : ControllerBase
    {
        private readonly IApiRequestDispatcher _apiRequestDispatcher;

        public RentsController(IApiRequestDispatcher apiRequestDispatcher)
        {
            _apiRequestDispatcher = apiRequestDispatcher;
        }

        [HttpPost]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> CreateRentAsync([FromBody] CreateRentRequestBody body, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(new CreateRentRequest(body), cancellationToken);
    }
}
