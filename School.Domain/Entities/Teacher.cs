using School.Domain.Common;
using School.Domain.Entities;

namespace School.Domain.Teacher;

public class Teacher:BaseEntity
{
    public string TeacherId { get; set; }
    public string Name { set; get; }
    public string Email { set; get; }
    public string Phone { set; get; }
    public string SubjectSpecialization { set; get; } = default!;
    public DateTime HireDate { set; get; }
    
    public ICollection<Class>  Classes { set; get; } = new List<Class>();
}