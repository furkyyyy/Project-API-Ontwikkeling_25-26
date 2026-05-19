using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.EF
{
    public class FilmRepo : IFilmRepo
    {
        private readonly AppDbContext _context;

        public FilmRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Film> GetAll()
        {
            return _context.Films.Include(f => f.Genre)
                .Include(f => f.Director)
                .AsNoTracking()
                .ToList();
        }

        public Film? GetById(int id)
        {
            return _context.Films.Include(f => f.Genre)
                .Include(f => f.Director)
                .AsNoTracking()
                .FirstOrDefault(f => f.Id == id);
        }

        public Film Add(Film film)
        {
            _context.Films.Add(film);
            _context.SaveChanges();
            return film;
        }

        public void Update(Film film)
        {
            _context.Films.Update(film);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var film = _context.Films.Find(id);
            if (film == null) return;

            _context.Films.Remove(film);
            _context.SaveChanges();
        }
    }
}
