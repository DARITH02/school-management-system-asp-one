using School.Application.Teachers.Dtos;

namespace School.Application.Classes.DTOs;

public class ClasseDto
{
    public int TeacherId { get; set; } = default;
    public int GradeLevel { get; set; }
    public string SectionId { get; set; } = default;
    
    public TeachersDto Teacher { get; set; }
}
public class CreateClassDto
{
    public int TeacherId { get; set; } = default;
    public int GradeLevel { get; set; }
    public string SectionId { get; set; } = default;
    
}