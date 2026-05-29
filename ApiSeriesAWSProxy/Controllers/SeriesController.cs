using ApiSeriesAWSProxy.Models;
using ApiSeriesAWSProxy.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace ApiSeriesAWSProxy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SeriesController : ControllerBase
    {
        private readonly RepositorySeries repo;

        public SeriesController(RepositorySeries repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public async Task<ActionResult<List<Serie>>> Get()
        {
            List<Serie> series = await this.repo.GetSeriesAsync();

            return Ok(series);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Serie>> Get(int id)
        {
            Serie serie = await this.repo.FindSerieAsync(id);
            if (serie == null)
            {
                return NotFound();
            }

            return Ok(serie);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Serie serie)
        {
            await this.repo.CreateSerieAsync(serie);

            return Created();
        }

        [HttpPut]
        public async Task<ActionResult> Put([FromBody] Serie serie)
        {
            int result = await this.repo.UpdateSerieAsync(serie);
            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            int result = await this.repo.DeleteSerieAsync(id);

            if (result == 0)
            {
                return NotFound();
            }
            else
            {
                return Ok();
            }
        }
    }
}