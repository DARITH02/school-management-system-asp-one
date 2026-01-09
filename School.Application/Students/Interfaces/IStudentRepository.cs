using School.Application.Common;
using School.Application.Students.DTOs;

namespace School.Application.Students.Interfaces
{
    public interface IStudentRepository
    {
        void Create(CreateStudentDto dto);
    }
}
