using Microsoft.EntityFrameworkCore;
using MoviesAPI_Project.Data;
using MoviesAPI_Project.Models;
using MoviesAPI_Project.Repositories.Interfaces;

namespace MoviesAPI_Project.Repositories.EF
{
    public class DirectorRepo : IDirectorRepo
    {
        private readonly AppDbContext _context;

        public DirectorRepo(AppDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Director> GetAll()
        {
            return _context.Directors.AsNoTracking().ToList();
        }

        public Director? GetById(int id)
        {
            return _context.Directors.AsNoTracking().FirstOrDefault(d => d.Id == id);
        }

        public Director Add(Director director)
        {
            _context.Directors.Add(director);
            _context.SaveChanges();
            return director;
        }

        public void Update(Director director)
        {
            _context.Directors.Update(director);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var director = _context.Directors.Find(id);
            if (director == null) return;

            _context.Directors.Remove(director);
            _context.SaveChanges();
        }
    }
}