namespace Lab14.DTO.Request
{
    public class StudentContactRequest
    {
        public int Id { get; set; }
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
