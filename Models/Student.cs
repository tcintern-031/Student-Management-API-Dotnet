using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(150)]
        public string Email { get; set; } = string.Empty;

        [Range(1, 100)]
        public int Age { get; set; }

        // Course name from the original Day 15 project
        [Required]
        [StringLength(100)]
        public string Course { get; set; } = string.Empty;

        // Link student profile to authentication account
        public int UserId { get; set; }

        public User? User { get; set; }

        // Courses this student has enrolled in
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}