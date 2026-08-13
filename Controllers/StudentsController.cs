using Microsoft.AspNetCore.Mvc;
using StudendPortal.Models;

namespace StudendPortal.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static readonly List<Student> Students = new()
        {
            new Student
            {
                Id = 1,
                Name = "Hamza",
                Email = "hamza@example.com",
                Age = 24,
                Course = "Computer Science"
            },
            new Student
            {
                Id = 2,
                Name = "Ali",
                Email = "ali@example.com",
                Age = 22,
                Course = "Software Engineering"
            },
            new Student
            {
                Id = 3,
                Name = "Ahmed",
                Email = "ahmed@example.com",
                Age = 23,
                Course = "Information Technology"
            }
        };

        // GET: api/students
        [HttpGet]
        public IActionResult GetAllStudents()
        {
            return Ok(Students);
        }

        // GET: api/students/1
        [HttpGet("{id}")]
        public IActionResult GetStudentById(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found"
                });
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public IActionResult AddStudent(Student student)
        {
            student.Id = Students.Count > 0
                ? Students.Max(s => s.Id) + 1
                : 1;

            Students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // PUT: api/students/1
        [HttpPut("{id}")]
        public IActionResult UpdateStudent(int id, Student updatedStudent)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found"
                });
            }

            student.Name = updatedStudent.Name;
            student.Email = updatedStudent.Email;
            student.Age = updatedStudent.Age;
            student.Course = updatedStudent.Course;

            return Ok(student);
        }

        // DELETE: api/students/1
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = Students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = "Student not found"
                });
            }

            Students.Remove(student);

            return NoContent();
        }
    }
}