using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.InMemory
{
    public class InMemoryGenreRepo : IGenreRepo
    {
        public IEnumerable<Genre> GetAll()
        {
            return InMemoryData.Genres;
        }

        public Genre? GetById(int id)
        {
            return InMemoryData.Genres.FirstOrDefault(g => g.Id == id);
        }

        public Genre Add(Genre genre)
        {
            var genres = InMemoryData.Genres;

            var nextId = genres.Any() ? genres.Max(g => g.Id) + 1 : 1;
            genre.Id = nextId;
            genres.Add(genre);
            return genre;
        }

        public void Update(Genre genre)
        {
            var existing = InMemoryData.Genres.FirstOrDefault(g => g.Id == genre.Id);
            if (existing == null) return;

            existing.Name = genre.Name;
            existing.Description = genre.Description;
        }

        public void Delete(int id)
        {
            var existing = InMemoryData.Genres.FirstOrDefault(g => g.Id == id);
            if (existing != null)
            {
                InMemoryData.Genres.Remove(existing);
            }
        }
    }
}
