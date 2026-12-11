
using Microsoft.AspNetCore.Mvc;
using StudentApi.Models;

namespace StudentApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly ILogger<StudentsController> _logger;

        public StudentsController(ILogger<StudentsController> logger)
        {
            _logger = logger;
        }
        private static List<Student> students = new List<Student>
        {
            new Student { Id = 1, Name = "Arun", Department = "CSE" },
            new Student { Id = 2, Name = "Priya", Department = "AI&DS" },
            new Student { Id = 3, Name = "Karthik", Department = "ECE" },
            new Student { Id = 4, Name = "Divya", Department = "IT" }
        };

        // GET: api/students
        [HttpGet]
        public ActionResult<List<Student>> GetAllStudents()
        {
            return Ok(students);
        }

        // GET: api/students/2
        [HttpGet("{id}")]
   
        public ActionResult<Student> GetStudentById(int id)
        {
            try
            {
                var student = students.FirstOrDefault(s => s.Id == id);

                if (student == null)
                {
                    _logger.LogWarning(
                        "Student with ID {StudentId} was not found.", id);

                    return NotFound(new
                    {
                        message = $"Student with ID {id} not found."
                    });
                }

                _logger.LogInformation(
                    "Student with ID {StudentId} retrieved successfully.", id);

                return Ok(student);
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while retrieving student with ID {StudentId}.", id);

                return StatusCode(500, new
                {
                    message = "An unexpected error occurred."
                });
            }
        }

        // POST: api/students
        [HttpPost]
        public ActionResult<Student> AddStudent(Student student)
        {
            students.Add(student);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.Id },
                student
            );
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public IActionResult DeleteStudent(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);

            if (student == null)
            {
                return NotFound(new
                {
                    message = $"Student with ID {id} not found."
                });
            }

            students.Remove(student);

            return NoContent();
        }


    }
}
