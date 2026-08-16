using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class Instructor
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        // Link to the authenticated user account
        public int UserId { get; set; }

        public User? User { get; set; }

        // Courses taught by this instructor
        public ICollection<Course> Courses { get; set; } = new List<Course>();
    }
}