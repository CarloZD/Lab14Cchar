using Lab14.Data;
using Lab14.DTO.Models;
using Lab14.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class EnrollmentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public EnrollmentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var enrollments = _context.Enrollments.Where(x => x.isActive == true).ToList();

            return Ok(enrollments);
        }

        [HttpPost]
        public IActionResult Enroll(EnrollmentRequest request)
        {
            bool studentExists = _context.Students.Any(x => x.StudentId == request.IdStudent && x.isActive == true);

            if (!studentExists)
            {
                return BadRequest("El estudiante no existe");
            }

            List<int> ids = request.Courses.Select(x => x.Id).Distinct().ToList();

            List<int> validCourses = _context.Courses
                .Where(x => ids.Contains(x.CourseId) && x.isActive == true)
                .Select(x => x.CourseId)
                .ToList();

            List<int> notFound = ids.Except(validCourses).ToList();

            if (notFound.Count > 0)
            {
                return NotFound("No existen los cursos: " + string.Join(", ", notFound));
            }

            List<int> alreadyEnrolled = _context.Enrollments
                .Where(x => x.StudentId == request.IdStudent && ids.Contains(x.CourseId) && x.isActive == true)
                .Select(x => x.CourseId)
                .ToList();

            if (alreadyEnrolled.Count > 0)
            {
                return BadRequest("El estudiante ya está matriculado en los cursos: " + string.Join(", ", alreadyEnrolled));
            }

            List<Enrollment> enrollments = validCourses.Select(courseId => new Enrollment
            {
                StudentId = request.IdStudent,
                CourseId = courseId,
                Date = DateTime.Now,
                isActive = true
            }).ToList();

            _context.Enrollments.AddRange(enrollments);
            _context.SaveChanges();

            return Ok(enrollments.Count);
        }
    }
}
