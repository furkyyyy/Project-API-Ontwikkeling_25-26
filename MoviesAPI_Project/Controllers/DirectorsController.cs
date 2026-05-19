using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DirectorsController : ControllerBase
    {
        private readonly IDirectorRepo _repository;

        public DirectorsController(IDirectorRepo repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Director>> GetDirectors()
        {
            var directors = _repository.GetAll();
            return Ok(directors);
        }

        [HttpGet("{id}")]
        public ActionResult<Director> GetDirector(int id)
        {
            var director = _repository.GetById(id);
            if (director == null) return NotFound();

            return Ok(director);
        }

        [HttpPost]
        public ActionResult<Director> CreateDirector(Director director)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = _repository.Add(director);
            return CreatedAtAction(nameof(GetDirector), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateDirector(int id, Director director)
        {
            if (id != director.Id) return BadRequest("ID mismatch");

            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Update(director);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteDirector(int id)
        {
            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Delete(id);
            return NoContent();
        }
    }
}
