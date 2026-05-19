using MoviesAPI_Project.Models;

namespace MoviesAPI_Project.Repositories.Interfaces
{
    public interface IDirectorRepo
    {
        IEnumerable<Director> GetAll();
        Director? GetById(int id);
        Director Add(Director director);
        void Update(Director director);
        void Delete(int id);
    }
}
