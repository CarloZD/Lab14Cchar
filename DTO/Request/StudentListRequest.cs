namespace Lab14.DTO.Request
{
    public class StudentListRequest
    {
        public int IdGrade { get; set; }
        public List<StudentItemRequest> Students { get; set; } = new();
    }
}
