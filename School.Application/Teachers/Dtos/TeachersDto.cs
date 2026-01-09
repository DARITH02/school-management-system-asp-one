using School.Application.Classes.DTOs;

namespace School.Application.Teachers.Dtos;

public class TeachersDto
{
    public int Id { get; set; }
    public string TeacherId { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Subjectspecialization { get; set; } = default!;
    public DateTime HireDate { get; set; }
    public DateTime UpdateAt { get; set; }

    public List<ClasseDto> Classes { get; set; } = new();

}

public class CreateTeacherDto
{
    public string TeacherId { get; set; }
    public string Name{ get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string SubjectSpecialization { get; set; } = default!;
    public DateTime HireDate { get; set; }
}