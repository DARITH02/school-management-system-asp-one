using Microsoft.EntityFrameworkCore;
using School.Application.Teachers.Interfaces;

using School.Domain.Teacher;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories;

public class TeacherRepository:ITeacherRepository
{
    private readonly SchoolDbContext _context;

    public TeacherRepository(SchoolDbContext context)
    {
        _context = context;
    }

    public void Create(Teacher teacher)
    {
        _context.Teachers.Add(teacher);
        _context.SaveChanges();
    }
    
    
    public IQueryable<Teacher> GetAll()
    {
        return _context.Teachers;
    }


    public Teacher? GetTeacherWithClasses(string teacherId)
    {
        return _context.Teachers.
            Include(t => t.Classes)
            .FirstOrDefault(t => t.TeacherId == teacherId);
    }

    public string? GenerateNextTeacherId()
    {
        return _context.Teachers.OrderByDescending(t => t.TeacherId).Select(t => t.TeacherId).FirstOrDefault();
    }

    public IQueryable<Teacher> GetAllWithClasses()
    {
        return _context.Teachers
            .Include(t => t.Classes); // load related classes
    }


    public bool Delete(int teacherId)
    {
        var teacher =_context.Teachers
            .Include(t=>t.Classes)
            .FirstOrDefault(t=>t.Id ==  teacherId);
     
        
        _context.Teachers.Remove(teacher);
        _context.SaveChanges();

        return true;

    }


    public bool Update( Teacher teacher)
    {
        /*
        var existingTeacher = _context.Teachers
            .FirstOrDefault(t => t.Id == teacher.Id);
            */
        var existingTeacher = _context.Teachers.Find(teacher.Id);

        if (existingTeacher == null)
            return false;
        
        
        existingTeacher.Name = teacher.Name;
        existingTeacher.Email = teacher.Email;
        existingTeacher.Phone = teacher.Phone;
        existingTeacher.HireDate = teacher.HireDate;
        existingTeacher.SubjectSpecialization = teacher.SubjectSpecialization;
        
        
        
        _context.SaveChanges();
        return true;
    }
    
    public Teacher GetById(int id) => _context.Teachers.Find(id);
    
    
    public Teacher GetByIdWithClasses(int id)
    {
        return _context.Teachers
            .Include(t => t.Classes)   // EF Core will load related Classes
            .FirstOrDefault(t => t.Id == id);
    }


    
    
    
}