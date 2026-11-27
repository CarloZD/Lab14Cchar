using Lab14.Data;
using Lab14.DTO.Models;
using Lab14.DTO.Request;
using Microsoft.AspNetCore.Mvc;

namespace Lab14.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly SchoolContext _context;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var students = _context.Students.Where(x => x.isActive == true).ToList();

            return Ok(students);
        }

        [HttpPost]
        public IActionResult Insert(StudentRequest request)
        {
            bool gradeExists = _context.Grades.Any(x => x.GradeId == request.Grade && x.isActive == true);

            if (!gradeExists)
            {
                return BadRequest("El grado no existe");
            }

            Student model = new Student
            {
                GradeId = request.Grade,
                FirstName = request.FirstName,
                LastName = request.LastName,
                Phone = request.Phone,
                Email = request.Email,
                isActive = true
            };

            _context.Students.Add(model);
            _context.SaveChanges();

            return Ok(model.StudentId);
        }

        [HttpPut]
        public IActionResult UpdateContact(StudentContactRequest request)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == request.Id && x.isActive == true);

            if (student == null)
            {
                return NotFound("El estudiante no existe");
            }

            student.Phone = request.Phone;
            student.Email = request.Email;
            _context.SaveChanges();

            return Ok();
        }

        [HttpPut]
        public IActionResult UpdatePersonal(StudentPersonalRequest request)
        {
            var student = _context.Students.FirstOrDefault(x => x.StudentId == request.Id && x.isActive == true);

            if (student == null)
            {
                return NotFound("El estudiante no existe");
            }

            student.FirstName = request.FirstName;
            student.LastName = request.LastName;
            _context.SaveChanges();

            return Ok();
        }

        [HttpPost]
        public IActionResult InsertByGrade(StudentListRequest request)
        {
            bool gradeExists = _context.Grades.Any(x => x.GradeId == request.IdGrade && x.isActive == true);

            if (!gradeExists)
            {
                return BadRequest("El grado no existe");
            }

            List<Student> students = request.Students.Select(x => new Student
            {
                GradeId = request.IdGrade,
                FirstName = x.FirstName,
                LastName = x.LastName,
                Phone = x.Phone,
                Email = x.Email,
                isActive = true
            }).ToList();

            _context.Students.AddRange(students);
            _context.SaveChanges();

            return Ok(students.Count);
        }
    }
}
