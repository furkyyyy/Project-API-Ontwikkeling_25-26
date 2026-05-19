using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.InMemory
{
    public class InMemoryFilmRepo : IFilmRepo
    {
        public IEnumerable<Film> GetAll()
        {
            return InMemoryData.Films;
        }

        public Film? GetById(int id)
        {
            return InMemoryData.Films.FirstOrDefault(f => f.Id == id);
        }

        public Film Add(Film film)
        {
            var films = InMemoryData.Films;
            var nextId = films.Any() ? films.Max(f => f.Id) + 1 : 1;
            film.Id = nextId;
            films.Add(film);
            return film;
        }

        public void Update(Film film)
        {
            var existing = InMemoryData.Films.FirstOrDefault(f => f.Id == film.Id);
            if (existing == null) return;

            existing.Title = film.Title;
            existing.ReleaseYear = film.ReleaseYear;
            existing.GenreId = film.GenreId;
            existing.DirectorId = film.DirectorId;
        }

        public void Delete(int id)
        {
            var existing = InMemoryData.Films.FirstOrDefault(f => f.Id == id);
            if (existing != null)
            {
                InMemoryData.Films.Remove(existing);
            }
        }
    }
}
