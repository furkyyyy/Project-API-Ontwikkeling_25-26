using MoviesAPI_Project.Models;

namespace MoviesAPI_Project.Repositories.Interfaces
{
    public interface IFilmRepo
    {
        IEnumerable<Film> GetAll();
        Film? GetById(int id);
        Film Add(Film film);
        void Update(Film film);
        void Delete(int id);
    }
}
