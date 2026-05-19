using MoviesAPI_Project.Models;

namespace MoviesAPI_Project.Data
{
    public class InMemoryData
    {
        public static List<Film> Films { get; }
        public static List<Genre> Genres { get; }
        public static List<Director> Directors { get; }
        static InMemoryData()
        {
            Films = new List<Film>
            {
                new Film { Id = 1, Title = "Star Wars: Episode III – Revenge of the Sith", ReleaseYear = 2005, GenreId = 3, DirectorId = 3 },
                new Film { Id = 2, Title = "Pulp Fiction", ReleaseYear = 1994, GenreId = 1, DirectorId = 2 },
                new Film { Id = 3, Title = "The Dark Knight", ReleaseYear = 2008, GenreId = 1, DirectorId = 1 },
                new Film { Id = 4, Title = "White Chicks", ReleaseYear = 2004, GenreId = 3, DirectorId = 4 }
            };

            Genres = new List<Genre>
            {
                new Genre { Id = 1, Name = "Action", Description = "Fast-paced movies with stunts" },
                new Genre { Id = 2, Name = "Sci-Fi", Description = "Science fiction and futuristic themes" },
                new Genre { Id = 3, Name = "Comedy", Description = "Humorous and entertaining films" }
            };

            Directors = new List<Director>
            {
                new Director { Id = 1, FirstName = "Christopher", LastName = "Nolan", BirthYear = 1970 },
                new Director { Id = 2, FirstName = "Quentin", LastName = "Tarantino", BirthYear = 1963 },
                new Director { Id = 3, FirstName = "George", LastName = "Lucas", BirthYear = 1944 },
                new Director { Id = 4, FirstName = "Keenen", LastName = "Ivory Wayans", BirthYear = 1958 }
            }; 
        }
    }
}
