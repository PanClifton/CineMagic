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

        // GET: api/<MoviesController>
        [HttpGet]
        public IEnumerable<string> Get()
        {
            return new string[] { "value1", "value2" };
        }

        // GET api/<MoviesController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        [HttpPost]
        [ProducesResponseType(typeof(void), 200)]
        public async Task<ActionResult> CreateAsync([FromBody] MovieDto movieToCreate, CancellationToken cancellationToken)
        {
            var result = await _apiRequestDispatcher.ProcessAsync(new CreateMovieApiRequest(movieToCreate), cancellationToken);
            return new NoContentResult();
        }
      

        // PUT api/<MoviesController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<MoviesController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
