using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FilmsController : ControllerBase
    {
        private readonly IFilmRepo _repository;

        public FilmsController(IFilmRepo repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Film>> GetFilms()
        {
            var films = _repository.GetAll();
            return Ok(films);
        }

        [HttpGet("{id}")]
        public ActionResult<Film> GetFilm(int id)
        {
            var film = _repository.GetById(id);
            if (film == null) return NotFound();

            return Ok(film);
        }

        [HttpPost]
        public ActionResult<Film> CreateFilm(Film film)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var created = _repository.Add(film);
            return CreatedAtAction(nameof(GetFilm), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public IActionResult UpdateFilm(int id, Film film)
        {
            if (id != film.Id) return BadRequest("ID mismatch");

            if (!ModelState.IsValid) return BadRequest(ModelState);

            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Update(film);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteFilm(int id)
        {
            var existing = _repository.GetById(id);
            if (existing == null) return NotFound();

            _repository.Delete(id);
            return NoContent();
        }
    }
}
