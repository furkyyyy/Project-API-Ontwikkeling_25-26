using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenresController : ControllerBase
    {
        private readonly IGenreRepo _repository;

        public GenresController(IGenreRepo repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Genre>> GetGenres()
        {
            var genres = _repository.GetAll();
            return Ok(genres);
        }

        [HttpGet("{id}")]
        public ActionResult<Genre> GetGenre(int id)
        {
            var genre = _repository.GetById(id);
            if (genre == null) return NotFound();

            return Ok(genre);
        }

        [HttpPost]
        public ActionResult<Genre> CreateGenre(Genre genre)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = _repository.Add(genre);
            return CreatedAtAction(nameof(GetGenre), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateGenre(int id, Genre genre)
        {
            if (id != genre.Id) return BadRequest("ID mismatch");

            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Update(genre);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteGenre(int id)
        {
            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Delete(id);
            return NoContent();
        }
    }
}
