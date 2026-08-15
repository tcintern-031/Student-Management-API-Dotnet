using Microsoft.AspNetCore.Mvc;
using StudentPortal.Models;

namespace StudentPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private static readonly List<Course> Courses = new()
        {
            new Course
            {
                Id = 1,
                Slug = "web-development",
                Title = "Web Development",
                Description = "Learn HTML, CSS, JavaScript, React, Next.js and modern web technologies.",
                Duration = "12 Weeks",
                Level = "Beginner",
                Instructor = "Ali Raza",
                Featured = true
            },
            new Course
            {
                Id = 2,
                Slug = "ai-engineering",
                Title = "AI Engineering",
                Description = "Introduction to Machine Learning, Deep Learning and AI applications.",
                Duration = "10 Weeks",
                Level = "Intermediate",
                Instructor = "Ahmed Khan",
                Featured = true
            },
            new Course
            {
                Id = 3,
                Slug = "dotnet-development",
                Title = ".NET Development",
                Description = "Build enterprise web applications using C#, ASP.NET Core and SQL Server.",
                Duration = "14 Weeks",
                Level = "Intermediate",
                Instructor = "Hamza Ali",
                Featured = false
            }
        };

        [HttpGet]
        public ActionResult<IEnumerable<Course>> GetCourses()
        {
            return Ok(Courses);
        }

        [HttpGet("{id}")]
        public ActionResult<Course> GetCourse(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound(new { message = "Course not found." });
            }

            return Ok(course);
        }

        [HttpPost]
        public ActionResult<Course> CreateCourse(Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            course.Id = Courses.Count == 0
                ? 1
                : Courses.Max(c => c.Id) + 1;

            Courses.Add(course);

            return CreatedAtAction(
                nameof(GetCourse),
                new { id = course.Id },
                course
            );
        }

        [HttpPut("{id}")]
        public IActionResult UpdateCourse(int id, Course updatedCourse)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound(new { message = "Course not found." });
            }

            course.Slug = updatedCourse.Slug;
            course.Title = updatedCourse.Title;
            course.Description = updatedCourse.Description;
            course.Duration = updatedCourse.Duration;
            course.Level = updatedCourse.Level;
            course.Instructor = updatedCourse.Instructor;
            course.Featured = updatedCourse.Featured;

            return Ok(course);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound(new { message = "Course not found." });
            }

            Courses.Remove(course);

            return NoContent();
        }
    }
}