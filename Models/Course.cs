using System.ComponentModel.DataAnnotations;

namespace StudentPortal.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Duration { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Level { get; set; } = string.Empty;

        public bool Featured { get; set; }

        // Instructor relationship
        public int? InstructorId { get; set; }

        public Instructor? Instructor { get; set; }

        // User who created the course
        public int? CreatedByUserId { get; set; }

        public User? CreatedByUser { get; set; }

        // Students enrolled in this course
        public ICollection<Enrollment> Enrollments { get; set; } = new List<Enrollment>();
    }
}