namespace Lab14.DTO.Request
{
    public class EnrollmentRequest
    {
        public int IdStudent { get; set; }
        public List<CourseIdRequest> Courses { get; set; } = new();
    }
}
