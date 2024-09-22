using CineMagic.Api.Application.Dispatcher;
using CineMagic.Api.Application.Handlers.Entites.DeleteEntity;
using CineMagic.Database.Entities;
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
 
        [Route("{id:guid}")]
        [HttpDelete]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> DeleteAsync(Guid id, CancellationToken cancellationToken)
            => await _apiRequestDispatcher.ProcessAsync(DeleteEntityApiRequest.CreateDeleteFor<GenreEntity>(id), cancellationToken);
    }
}
