using Lab14.Data;
using Lab14.DTO.Models;
using Lab14.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public CoursesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var courses = _context.Courses.Where(x => x.isActive == true).ToList();

            return Ok(courses);
        }

        [HttpPost]
        public IActionResult Insert(CourseRequest request)
        {
            Course model = new Course
            {
                Name = request.Name,
                Credit = request.Credit,
                isActive = true
            };

            _context.Courses.Add(model);
            _context.SaveChanges();

            return Ok(model.CourseId);
        }

        [HttpDelete]
        public IActionResult Delete(CourseIdRequest request)
        {
            var course = _context.Courses.FirstOrDefault(x => x.CourseId == request.Id && x.isActive == true);

            if (course == null)
            {
                return NotFound("El curso no existe");
            }

            course.isActive = false;
            DeactivateEnrollments(new List<int> { course.CourseId });
            _context.SaveChanges();

            return Ok();
        }

        [HttpDelete]
        public IActionResult DeleteList(List<CourseIdRequest> request)
        {
            List<int> ids = request.Select(x => x.Id).Distinct().ToList();

            var courses = _context.Courses
                .Where(x => ids.Contains(x.CourseId) && x.isActive == true)
                .ToList();

            List<int> notFound = ids.Except(courses.Select(x => x.CourseId)).ToList();

            if (notFound.Count > 0)
            {
                return NotFound("No existen los cursos: " + string.Join(", ", notFound));
            }

            foreach (var course in courses)
            {
                course.isActive = false;
            }

            DeactivateEnrollments(ids);
            _context.SaveChanges();

            return Ok(courses.Count);
        }

        // Al eliminar un curso también se anulan sus matrículas
        private void DeactivateEnrollments(List<int> courseIds)
        {
            var enrollments = _context.Enrollments
                .Where(x => courseIds.Contains(x.CourseId) && x.isActive == true)
                .ToList();

            foreach (var enrollment in enrollments)
            {
                enrollment.isActive = false;
            }
        }
    }
}
