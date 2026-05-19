using MoviesAPI_Project.Models;

namespace MoviesAPI_Project.Repositories.Interfaces
{
    public interface IGenreRepo
    {
        IEnumerable<Genre> GetAll();
        Genre? GetById(int id);
        Genre Add(Genre genre);
        void Update(Genre genre);
        void Delete(int id);
    }
}
