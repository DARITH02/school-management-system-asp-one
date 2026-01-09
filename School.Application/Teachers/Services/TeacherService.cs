
using School.Application.Classes.DTOs;
using School.Application.Common;

using School.Domain.Teacher;
using School.Application.Teachers.Dtos;
using School.Application.Teachers.Interfaces;
using School.Domain.Entities;

namespace School.Application.Teachers.Services;

public class TeacherService : ITeacherService
{
    private readonly ITeacherRepository _teacherRepository;

    public TeacherService(ITeacherRepository teacherRepository)
    {
        _teacherRepository = teacherRepository;
    }

    public Result Create(CreateTeacherDto dto)
    {
        var teacher = new Teacher
        {
            TeacherId = GenerateNextTeacherId(),
            Name = dto.Name,
            Email = dto.Email,
            Phone = dto.Phone,
            SubjectSpecialization = dto.SubjectSpecialization,
            HireDate = dto.HireDate
        };
        _teacherRepository.Create(teacher);
        return Result.Ok("Teacher Created Successfully");
    }

    public Result<List<TeachersDto>> GetAll()
    {
        var teachers = _teacherRepository.GetAll().Select(t => new TeachersDto
        {
            Id = t.Id,
            TeacherId = t.TeacherId,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Subjectspecialization = t.SubjectSpecialization,
            HireDate = t.HireDate
        }).ToList();

        return Result<List<TeachersDto>>.Ok(teachers);

    }

    public Result<TeachersDto> GetTeacherWithClasses(string teacherId)
    {
        var teacher = _teacherRepository.GetTeacherWithClasses(teacherId);

        if (teacher == null)
            return Result<TeachersDto>.Fail("Teacher not found");

        var result = new TeachersDto
        {
            TeacherId = teacher.TeacherId,
            Name = teacher.Name,
            Email = teacher.Email,
            Classes = teacher.Classes.Select(c => new ClasseDto()
            {
                TeacherId = c.TeacherId,
                GradeLevel = c.GradeLevel,
                SectionId = c.SectionId
            }).ToList()
        };

        return Result<TeachersDto>.Ok(result);
    }


    public Result<PagedResult<TeachersDto>> GetPaged(int page, int pageSize, string? search = "", string? sort = "")
    {
        // use the new repository method
        var query = _teacherRepository.GetAllWithClasses();

        // 🔍 Search
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.Name.Contains(search) ||
                t.Email.Contains(search) ||
                t.SubjectSpecialization.Contains(search));
        }

        // ↕ Sorting
        query = sort switch
        {
            "name" => query.OrderBy(t => t.Name),
            "hireDate" => query.OrderBy(t => t.HireDate),
            _ => query.OrderByDescending(t => t.TeacherId)
        };

        var totalCount = query.Count();

        var items = query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(t => new TeachersDto
            {
                Id = t.Id,
                TeacherId = t.TeacherId,
                Name = t.Name,
                Email = t.Email,
                Phone = t.Phone,
                Subjectspecialization = t.SubjectSpecialization,
                HireDate = t.HireDate,
                Classes = t.Classes.Select(c => new ClasseDto
                {
                    TeacherId = c.TeacherId,
                    GradeLevel = c.GradeLevel,
                    SectionId = c.SectionId
                }).ToList()
            })
            .ToList();

        var pagedResult = new PagedResult<TeachersDto>
        {
            Items = items,
            PageNumber = page,
            PageSize = pageSize,
            TotalItems = totalCount
        };

        return Result<PagedResult<TeachersDto>>.Ok(pagedResult);
    }


    public string GenerateNextTeacherId()
    {
        var lastId = _teacherRepository.GenerateNextTeacherId();
        if (string.IsNullOrEmpty(lastId))
            return "TCH001";

        var numberPart = int.Parse(lastId.Replace("TCH", ""));

        return $"TCH{(numberPart + 1).ToString("D3")}";
    }


    public Result Delete(int teacherId)
    {
        try
        {
            /*_teacherRepository.Delete(teacherId);
            return Result.Ok("Teacher deleted successfully.");*/

            var teacher = _teacherRepository.GetById(teacherId);
            if (teacher == null)
                return Result.Fail("Teacher not found");

            _teacherRepository.Delete(teacherId);

            return Result.Ok("Teacher deleted successfully");

        }
        catch (InvalidOperationException ex)
        {
            throw new ApplicationException(ex.Message);
        }
    }

    /*public Result Update(int id,TeachersDto dto)
    {

        var teacher = _teacherRepository.GetByIdWithClasses(id);
        if (teacher == null)
                return Result.Fail("Teacher not found");

        /*var teacher = new Teacher
        {
            TeacherId =  dto.TeacherId,
            Phone = dto.Phone,
            Email = dto.Email,
            Name = dto.Name,
            HireDate =  dto.HireDate,
            SubjectSpecialization= dto.Subjectspecialization
        };#1#
        /*

        var update = _teacherRepository.Update(teacher);
        if(!update)
            return Result.Fail("Teacher not updated");

        return Result.Ok("Teacher updated successfully.");#1#



        teacher.Name = dto.Name;
        teacher.Email = dto.Email;
        teacher.Phone = dto.Phone;
        teacher.SubjectSpecialization = dto.Subjectspecialization;
        teacher.HireDate = dto.HireDate;
        teacher.Updated = DateTime.UtcNow;


        // Sync classes (GradeLevel + SectionId)
        var dtoClassKeys = dto.Classes.Select(c => (c.GradeLevel, c.SectionId)).ToList();

        teacher.Classes.RemoveAll(c => !dtoClassKeys.Contains((c.GradeLevel, c.SectionId)));

        foreach (var cDto in dto.Classes)
        {
            if (!teacher.Classes.Any(c => c.GradeLevel == cDto.GradeLevel && c.SectionId == cDto.SectionId))
            {
                teacher.Classes.Add(new Classes
                {
                    TeacherId = teacher.Id,
                    GradeLevel = cDto.GradeLevel,
                    SectionId = cDto.SectionId
                });
            }
        }

        _teacherRepository.Update(teacher);
        return Result.Ok("Teacher updated successfully");

    }*/

    public Result<TeachersDto> GetById(int id)
    {
        var teacher = _teacherRepository.GetById(id);

        if (teacher == null)
            return Result<TeachersDto>.Fail("Teacher not found");

        return Result<TeachersDto>.Ok(new TeachersDto
        {
            Id = teacher.Id,
            Name = teacher.Name,
            Email = teacher.Email,
            Phone = teacher.Phone,
            Subjectspecialization = teacher.SubjectSpecialization,
            HireDate = teacher.HireDate,
            TeacherId = teacher.TeacherId,
        });
    }






    public Result<TeachersDto> GetByIdWithClasses(int id)
    {
        var teacher = _teacherRepository.GetByIdWithClasses(id);

        if (teacher == null)
            return Result<TeachersDto>.Fail("Teacher not found");

        return Result<TeachersDto>.Ok(new TeachersDto
        {
            Id = teacher.Id,
            TeacherId = teacher.TeacherId,
            Name = teacher.Name,
            Email = teacher.Email,
            Phone = teacher.Phone,
            Subjectspecialization = teacher.SubjectSpecialization,
            HireDate = teacher.HireDate,
            Classes = teacher.Classes.Select(c => new ClasseDto
            {
                TeacherId = teacher.Id,
                GradeLevel = c.GradeLevel,
                SectionId = c.SectionId
            }).ToList()
        });
    }

    public Result Update(int id, TeachersDto dto)
    {
        var teacher = _teacherRepository.GetByIdWithClasses(id);
        if (teacher == null)
            return Result.Fail("Teacher not found");

        // Update teacher fields
        teacher.Name = dto.Name;
        teacher.Email = dto.Email;
        teacher.Phone = dto.Phone;
        teacher.SubjectSpecialization = dto.Subjectspecialization;
        teacher.HireDate = dto.HireDate;
        teacher.Updated = DateTime.UtcNow;

        // Sync classes
        var dtoClassKeys = dto.Classes.Select(c => (c.GradeLevel, c.SectionId)).ToList();

        // Remove classes not in DTO
        var classesToRemove = teacher.Classes
            .Where(c => !dtoClassKeys.Contains((c.GradeLevel, c.SectionId)))
            .ToList();

        foreach (var c in classesToRemove)
            teacher.Classes.Remove(c);

        // Add or update classes
        foreach (var cDto in dto.Classes)
        {
            var existingClass = teacher.Classes
                .FirstOrDefault(c => c.GradeLevel == cDto.GradeLevel && c.SectionId == cDto.SectionId);

            if (existingClass == null)
            {
                teacher.Classes.Add(new Class
                {
                    TeacherId = teacher.Id,
                    GradeLevel = cDto.GradeLevel,
                    SectionId = cDto.SectionId
                });
            }
            else
            {
                // Optional: update fields if needed
                existingClass.GradeLevel = cDto.GradeLevel;
                existingClass.SectionId = cDto.SectionId;
            }
        }

        // Save changes
        _teacherRepository.Update(teacher);

        return Result.Ok("Teacher updated successfully");
    }


}


