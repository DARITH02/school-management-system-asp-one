using School.Application.Common;
using School.Application.Students.DTOs;
using School.Application.Students.Interfaces;

namespace School.Application.Students.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public Result Create(CreateStudentDto dto)
        {
            _repository.Create(dto);
            return Result.Ok("Student created successfully");
        }
    }
}
