using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab14.DTO.Models
{
    public class Student
    {
        public int StudentId { get; set; }

        [MaxLength(45)]
        public string FirstName { get; set; } = string.Empty;

        [MaxLength(45)]
        public string LastName { get; set; } = string.Empty;

        [MaxLength(45)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(45)]
        public string Email { get; set; } = string.Empty;

        public bool isActive { get; set; }

        public int GradeId { get; set; }

        [JsonIgnore]
        public Grade? Grade { get; set; }

        [JsonIgnore]
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
