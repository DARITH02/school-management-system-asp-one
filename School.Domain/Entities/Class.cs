using School.Domain.Common;
using School.Domain.Entities;
namespace School.Domain.Entities;

public class Class:BaseEntity
{
   // public int ClassId { get; set; }
    public int TeacherId { get; set; } = default;
    public School.Domain.Teacher.Teacher Teacher { get; set; } = default;
    public int GradeLevel{ get; set; }
    public string SectionId { get; set; } = default;
}