using School.Application.Common;
using School.Application.Parents.DTOs;

namespace School.Application.Parents.Interfaces;

public interface IParentService
{
    Result Create(CreateParentDto dto);
    Result<List<ParentDto>> GetAll();

    Result<PagedResult<ParentDto>> GetPaged(int page,int paseSize,string? search="",string? sort="");
    Result<ParentDto> GetById(int id);
    Result Update(int id, ParentDto dto);
    Result Delete(int id);


}