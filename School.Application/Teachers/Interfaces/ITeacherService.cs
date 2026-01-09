using School.Application.Common;
using School.Application.Teachers.Dtos;

namespace School.Application.Teachers.Interfaces;

public interface ITeacherService
{
    Result Create(CreateTeacherDto dto);
    Result<List<TeachersDto>> GetAll();
    Result<TeachersDto> GetTeacherWithClasses(string teacherId);
    Result<PagedResult<TeachersDto>> GetPaged(
        int page,
        int pageSize,
        string? search = "",
        string? sort = "");

    public string GenerateNextTeacherId();
    Result<TeachersDto> GetById(int id);
    Result Delete(int teacherId);
    Result Update(int id, TeachersDto dto);
    Result<TeachersDto> GetByIdWithClasses(int id);
}
