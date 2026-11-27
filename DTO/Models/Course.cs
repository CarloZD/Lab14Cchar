using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab14.DTO.Models
{
    public class Course
    {
        public int CourseId { get; set; }

        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;

        public int Credit { get; set; }

        public bool isActive { get; set; }

        [JsonIgnore]
        public List<Enrollment> Enrollments { get; set; } = new();
    }
}
