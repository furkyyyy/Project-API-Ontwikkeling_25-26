using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace MoviesAPI_Project.Models
{
    public class Director
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "First name must be between 2 and 50 characters long.")]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50, MinimumLength = 2,
            ErrorMessage = "Last name must be between 2 and 50 characters long.")]
        public string LastName { get; set; }
        public int BirthYear { get; set; }
        [JsonIgnore]
        public List<Film> Films { get; set; } = new List<Film>();
    }
}
