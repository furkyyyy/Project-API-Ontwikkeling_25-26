using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MoviesAPI_Project.Models
{
    public class Genre
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Genre name must be between 2 and 50 characters long.")]
        public string Name { get; set; }

        [StringLength(500,
            ErrorMessage = "Description can't exceed 500 characters.")]
        public string Description { get; set; }

        [JsonIgnore]
        public List<Film> Films { get; set; } = new List<Film>();
    }
}
