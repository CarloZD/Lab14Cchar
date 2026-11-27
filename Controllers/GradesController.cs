using Lab14.Data;
using Lab14.DTO.Models;
using Lab14.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GradesController : ControllerBase
    {
        private readonly SchoolContext _context;

        public GradesController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var grades = _context.Grades.Where(x => x.isActive == true).ToList();

            return Ok(grades);
        }

        [HttpPost]
        public IActionResult Insert(GradeRequest request)
        {
            Grade model = new Grade
            {
                Name = request.Name,
                Description = request.Description,
                isActive = true
            };

            _context.Grades.Add(model);
            _context.SaveChanges();

            return Ok(model.GradeId);
        }

        [HttpDelete]
        public IActionResult Delete(GradeIdRequest request)
        {
            var grade = _context.Grades.FirstOrDefault(x => x.GradeId == request.Id && x.isActive == true);

            if (grade == null)
            {
                return NotFound("El grado no existe");
            }

            bool hasStudents = _context.Students.Any(x => x.GradeId == request.Id && x.isActive == true);

            if (hasStudents)
            {
                return BadRequest("No se puede eliminar un grado que tiene estudiantes");
            }

            grade.isActive = false;
            _context.SaveChanges();

            return Ok();
        }
    }
}
