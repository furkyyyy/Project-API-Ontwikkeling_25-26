using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.InMemory
{
    public class InMemoryDirectorRepo : IDirectorRepo
    {
        public IEnumerable<Director> GetAll()
        {
            return InMemoryData.Directors;
        }

        public Director? GetById(int id)
        {
            return InMemoryData.Directors.FirstOrDefault(d => d.Id == id);
        }

        public Director Add(Director director)
        {
            var directors = InMemoryData.Directors;
            var nextId = directors.Any() ? directors.Max(d => d.Id) + 1 : 1;
            director.Id = nextId;
            directors.Add(director);
            return director;
        }

        public void Update(Director director)
        {
            var existing = InMemoryData.Directors.FirstOrDefault(d => d.Id == director.Id);
            if (existing == null) return;

            existing.FirstName = director.FirstName;
            existing.LastName = director.LastName;
            existing.BirthYear = director.BirthYear;
        }

        public void Delete(int id)
        {
            var existing = InMemoryData.Directors.FirstOrDefault(d => d.Id == id);
            if (existing != null)
            {
                InMemoryData.Directors.Remove(existing);
            }
        }
    }
}
