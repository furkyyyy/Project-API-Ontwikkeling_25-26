using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.EF
{
    public class GenreRepo : IGenreRepo
    {
        private readonly AppDbContext _context;

        public GenreRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Genre> GetAll()
        {
            return _context.Genres.AsNoTracking().ToList();
        }

        public Genre? GetById(int id)
        {
            return _context.Genres.AsNoTracking().FirstOrDefault(g => g.Id == id);
        }

        public Genre Add(Genre genre)
        {
            _context.Genres.Add(genre);
            _context.SaveChanges();
            return genre;
        }

        public void Update(Genre genre)
        {
            _context.Genres.Update(genre);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var genre = _context.Genres.Find(id);
            if (genre == null) return;

            _context.Genres.Remove(genre);
            _context.SaveChanges();
        }
    }
}
