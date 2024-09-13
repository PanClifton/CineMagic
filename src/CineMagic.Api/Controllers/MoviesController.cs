using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Movies.CreateMovie;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CineMagic.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MoviesController : ControllerBase
    {
        private readonly IApiRequestDispatcher _apiRequestDispatcher;

        public MoviesController(IApiRequestDispatcher apiRequestDispatcher)
        {
            _apiRequestDispatcher = apiRequestDispatcher;
        }

     

        [HttpPost]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] MovieDto movieToCreate, CancellationToken cancellationToken)
        {
            var result = await _apiRequestDispatcher.ProcessAsync(new CreateMovieApiRequest(movieToCreate), cancellationToken);
            return new NoContentResult();
        }
    }
}
