
using School.Domain.Parent;
using School.Domain.Teacher;
namespace School.Application.Teachers.Interfaces;

public interface ITeacherRepository
{
    void Create(Teacher teacher); 
    IQueryable<Teacher> GetAll();
    string? GenerateNextTeacherId();
    Teacher? GetTeacherWithClasses(string teacherId);
    
    IQueryable<Teacher> GetAllWithClasses();

    Teacher? GetById(int id);
    bool Update(Teacher teacher);
    bool Delete(int id);
    
    Teacher? GetByIdWithClasses(int id);

    
}