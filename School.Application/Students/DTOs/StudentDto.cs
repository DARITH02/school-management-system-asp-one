namespace School.Application.Students.DTOs
{
    public class StudentDto
    {
        public required string FullName { get; set; }
        public required string Email { get; set; }
        public int ClassId { get; set; }
    }
    public class CreateStudentDto
    {
        public string FullName { get; set; } = null!;
        public int ClassId { get; set; }
    }
}
