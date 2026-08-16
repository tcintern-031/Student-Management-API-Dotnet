using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentPortal.Data;
using StudentPortal.Models;
using Microsoft.AspNetCore.Authorization;

namespace StudentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/enrollments
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> GetEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .ToListAsync();

            return Ok(enrollments);
        }

        // GET: api/enrollments/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetEnrollment(int id)
        {
            var enrollment = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
            {
                return NotFound(new
                {
                    message = "Enrollment not found."
                });
            }

            return Ok(enrollment);
        }

        // POST: api/enrollments
        [HttpPost]
        public async Task<ActionResult<Enrollment>> CreateEnrollment(
            Enrollment enrollment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var studentExists = await _context.Students
                .AnyAsync(s => s.Id == enrollment.StudentId);

            if (!studentExists)
            {
                return BadRequest(new
                {
                    message = "Student not found."
                });
            }

            var courseExists = await _context.Courses
                .AnyAsync(c => c.Id == enrollment.CourseId);

            if (!courseExists)
            {
                return BadRequest(new
                {
                    message = "Course not found."
                });
            }

            var alreadyEnrolled = await _context.Enrollments
                .AnyAsync(e =>
                    e.StudentId == enrollment.StudentId &&
                    e.CourseId == enrollment.CourseId);

            if (alreadyEnrolled)
            {
                return Conflict(new
                {
                    message = "Student is already enrolled in this course."
                });
            }

            enrollment.EnrolledAt = DateTime.UtcNow;

            _context.Enrollments.Add(enrollment);

            await _context.SaveChangesAsync();

            return CreatedAtAction(
                nameof(GetEnrollment),
                new { id = enrollment.Id },
                enrollment
            );
        }

        // DELETE: api/enrollments/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments
                .FirstOrDefaultAsync(e => e.Id == id);

            if (enrollment == null)
            {
                return NotFound(new
                {
                    message = "Enrollment not found."
                });
            }

            _context.Enrollments.Remove(enrollment);

            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}