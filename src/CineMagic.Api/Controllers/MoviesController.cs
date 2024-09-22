using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Api.Application.Handlers.Movies.CreateMovie;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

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
                
        [HttpDelete]
        [Route("{id:guid}")]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(DeleteEntityApiRequest.CreateDeleteFor<MovieEntity>(id), cancellationToken);
                
        [HttpGet]
        [Route("{id:guid}")]
        [ProducesResponseType(typeof(MovieDto), 200)]
        public async Task<ActionResult> GetAsync(Guid id, CancellationToken cancellationToken)
           => await _apiRequestDispatcher.ProcessAsync(new GetMovieByIdApiRequest(id), cancellationToken);
    }
}
