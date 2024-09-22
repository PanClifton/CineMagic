using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Api.Application.Handlers.Genres.CreateGenre;
using CineMagic.Api.Application.Handlers.Genres.GetAllGenres;
using CineMagic.Database.Entities;
using CineMagic.Models.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace CineMagic.Api.Controllers
{
    [Route("api/genres")]
    [ApiController]
    public class GenresController : ControllerBase
    {
        private readonly IApiRequestDispatcher _apiRequestDispatcher;

        public GenresController(IApiRequestDispatcher apiRequestDispatcher)
        {
            _apiRequestDispatcher = apiRequestDispatcher;
        }


        [HttpPost]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> CreateAsync([FromQuery] string genre, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(new CreateGenreApiRequest(genre), cancellationToken);


        [Route("{id:guid}")]
        [HttpDelete]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(DeleteEntityApiRequest.CreateDeleteFor<GenreEntity>(id), cancellationToken);

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<GenreDto>), 200)]
        public async Task<ActionResult> GetAllAsync(CancellationToken cancellationToken)
           => await _apiRequestDispatcher.ProcessAsync(new GetAllGenresRequest(), cancellationToken);
    }
}
