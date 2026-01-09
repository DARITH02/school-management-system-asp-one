using School.Application.Common;
using School.Application.Parents.DTOs;
using School.Application.Parents.Interfaces;
using School.Domain.Parent;

namespace School.Application.Parents.Services;

public class ParentService : IParentService
{
    private readonly IParentRepository _repository;
    public ParentService(IParentRepository repository)
    {
        _repository = repository;
    }
  
    
    public Result Create(CreateParentDto dto)
    {
        var parent = new Parent
        {
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address
        };

        _repository.Create(parent);

        return Result.Ok("Parent created successfully");
    }

    
    public Result<List<ParentDto>> GetAll()
    {
        var parents = _repository.GetAll()
            .Select(p => new ParentDto
            {
                Id = p.Id,
                Name = p.Name ,
                Phone = p.Phone,
                Email = p.Email,
                Address = p.Address
            })
            .ToList();

        return Result<List<ParentDto>>.Ok(parents);
    }
    public Result<PagedResult<ParentDto>> GetPaged(
        int page,
        int pageSize,
        string? search = null,
        string? sort = null
    )
    {
        var query = _repository.GetAll();

        // SEARCH
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p =>
                p.Name.Contains(search) ||
                p.Email.Contains(search) ||
                p.Phone.Contains(search));
        }

        // SORT
        query = sort switch
        {
            "name_asc" => query.OrderBy(p => p.Name),
            "name_desc" => query.OrderByDescending(p => p.Name),
            "id_asc" => query.OrderBy(p => p.Id),
            "id_desc" => query.OrderByDescending(p => p.Id),
            _ => query.OrderBy(p => p.Id) // default
        };

        int totalItems = query.Count();

        // 📄 PAGINATION
        var parents = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(p => new ParentDto
            {
                Id = p.Id,
                Name = p.Name,
                Email = p.Email,
                Phone = p.Phone,
                Address = p.Address
            })
            .ToList();

        var pagedResult = new PagedResult<ParentDto>
        {
            Items = parents,
            PageNumber = page,
            PageSize = pageSize,
            TotalItems = totalItems
        };

        return Result<PagedResult<ParentDto>>.Ok(pagedResult);
    }
    public Result<ParentDto>GetById(int id)
    {
        var parent = _repository.GetById(id);
        if (parent == null)
            return Result<ParentDto>.Fail("Parent not found");


        return Result<ParentDto>.Ok(new ParentDto
        {
            Id = parent.Id,
            Name = parent.Name,
            Email = parent.Email,
            Phone = parent.Phone,
            Address = parent.Address
            
        });
    }


    public Result Update(int id, ParentDto dto)
    {
        var parent = _repository.GetById(id);
        if(parent== null)return Result.Fail("Parent not found");
        
        parent.Name = dto.Name;
        parent.Email = dto.Email;
        parent.Phone = dto.Phone;
        parent.Address = dto.Address;
        parent.Updated=DateTime.UtcNow;
        _repository.Update(parent);
        
        return Result.Ok("Parent updated successfully");
    }

    public Result Delete(int id)
    {
        var parent = _repository.GetById(id);
            if(parent == null)
                    return Result.Fail("Parent not found");
            
        _repository.Delete(id);
        return Result.Ok("Parent deleted successfully");
    }
}