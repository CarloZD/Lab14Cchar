using System.Text.Json.Serialization;

namespace Lab14.DTO.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }

        public DateTime Date { get; set; }

        public bool isActive { get; set; }

        public int StudentId { get; set; }

        [JsonIgnore]
        public Student? Student { get; set; }

        public int CourseId { get; set; }

        [JsonIgnore]
        public Course? Course { get; set; }
    }
}
