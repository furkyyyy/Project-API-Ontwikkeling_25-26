using System.ComponentModel.DataAnnotations;

namespace MoviesAPI_Project.Models
{
    public class Film
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 1,
            ErrorMessage = "Title must be between 1 and 50 characters long.")]
        public string Title { get; set; }
        public int ReleaseYear { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Genre ID must be a positive number.")]
        public int GenreId { get; set; }

        [Required]
        [Range(1, int.MaxValue,
            ErrorMessage = "Director ID must be a positive number.")]
        public int DirectorId { get; set; }
        public Genre? Genre { get; set; }
        public Director? Director { get; set; }
    }
}
