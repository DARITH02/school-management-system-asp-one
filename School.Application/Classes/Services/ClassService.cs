using School.Application.Classes.DTOs;
using School.Application.Classes.Interfaces;
using School.Application.Common;

using School.Domain.Entities;

namespace School.Application.Classes.Services;

public class ClassService : IClassService
{
    private readonly IClassRepository  _classRepository;

    public  ClassService(IClassRepository classRepository)
    {
        _classRepository = classRepository;
    }

    public Result Create(CreateClassDto dto)
    {
        var entity = new Class
        {
           
            TeacherId = dto.TeacherId,
            GradeLevel = dto.GradeLevel,
            SectionId = dto.SectionId
            
        };
        _classRepository.Create(entity);
        return Result.Ok("Class Created Successfully");
    }
    
    public Result<List<ClasseDto>> GetAll()
    {
        var classes = _classRepository.GetAll().Select(c=>new ClasseDto
        {
            TeacherId = c.TeacherId,
            GradeLevel = c.GradeLevel,
            SectionId = c.SectionId,
        }).ToList();
        
        return Result<List<ClasseDto>>.Ok(classes);
    }

    public Result<PagedResult<ClasseDto>> GetPaged(int page, int pageSize, string search = "", string sort = "")
    {


        var result = new PagedResult<ClasseDto>
        {
            
            PageNumber = page,
            PageSize = pageSize,
            TotalItems = _classRepository.GetAll().Count(),
        };
        
        return Result<PagedResult<ClasseDto>>.Ok(result);
    }
}