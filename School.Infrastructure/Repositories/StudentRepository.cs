using School.Application.Students.DTOs;
using School.Application.Students.Interfaces;
using School.Infrastructure.Data;

namespace School.Infrastructure.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SchoolDbContext _context;

        public StudentRepository(SchoolDbContext context)
        {
            _context = context;
        }

        public void Create(CreateStudentDto dto)
        {
            var student = new Student
            {
                FullName = dto.FullName,
                ClassId = dto.ClassId
            };

            _context.Students.Add(student);
            _context.SaveChanges();
        }
    }
}
