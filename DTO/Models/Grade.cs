using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab14.DTO.Models
{
    public class Grade
    {
        public int GradeId { get; set; }

        [MaxLength(45)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(45)]
        public string Description { get; set; } = string.Empty;

        public bool isActive { get; set; }

        [JsonIgnore]
        public List<Student> Students { get; set; } = new();
    }
}
