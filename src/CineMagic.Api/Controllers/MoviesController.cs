using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Api.Application.Handlers.Movies.CreateMovie;
using CineMagic.Database.DataAccessLayer.Commands.Movies.CreateMovie;
using CineMagic.Database.Entities;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace CineMagic.Api.Controllers
{
    [Route("api/movies")]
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
        public async Task<ActionResult> CreateAsync([FromBody] CreateMovieApiRequestBody movieToCreate, CancellationToken cancellationToken) 
            => await _apiRequestDispatcher.ProcessAsync(new CreateMovieApiRequest(movieToCreate), cancellationToken);

     
        [HttpPost]
        [Route("{id:guid}/genres")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> AddGenresAsync(Guid id, [FromBody] MovieAddGenresApiRequestBody body, CancellationToken cancellationToken)
          => await _apiRequestDispatcher.ProcessAsync(new MovieAddGenresApiRequest(id, body), cancellationToken);

        [Route("{id:guid}")]
        [HttpDelete]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(DeleteEntityApiRequest.CreateDelete<MovieEntity>(id), cancellationToken);
    }
}
