using School.Application.Classes.DTOs;
using School.Application.Common;
using School.Application.Teachers.Dtos;

namespace School.Application.Classes.Interfaces;

public interface IClassService
{
    Result Create(CreateClassDto dto);
    Result<List<ClasseDto>> GetAll();
    Result<PagedResult<ClasseDto>> GetPaged(int page, int pageSize, string search="",string sort="");
    
    
    
    
}