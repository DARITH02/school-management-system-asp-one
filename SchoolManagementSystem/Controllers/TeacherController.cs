using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using School.Application.Classes.DTOs;
using School.Application.Teachers.Dtos;
using School.Application.Teachers.Interfaces;
using School.Domain.Teacher;

namespace Shool.Web.Controllers;

public class TeacherController : Controller
{

    private readonly ITeacherService _teacherService;

    public TeacherController(ITeacherService teacherService)
    {
        _teacherService = teacherService;
    }
    
    // GET
  
    public IActionResult Index()
    {
        return View();
    }
    
    [HttpGet]
    public IActionResult Create()
    {
        var teacherId = _teacherService.GenerateNextTeacherId();
        ViewBag.TeacherId = teacherId;
        return View();
    }

    
    [HttpGet]
    public IActionResult GetPaged(
        int page = 1,
        int pageSize = 6,
        string? search = "",
        string? sort = "")
    {
        var result = _teacherService.GetPaged(page, pageSize, search, sort);

        return Json(result);
    }


    [HttpPost]
    public IActionResult Create(CreateTeacherDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = _teacherService.Create(dto);

        if (result.Success)
        {
            TempData["SuccessMessage"]="Teacher Create Successfully.";
            return RedirectToAction("Index");
        }
        TempData["ErrorMessage"] = "Create Failed.";
        return View(dto);
    }
    

    [HttpGet]
    public IActionResult TeacherClasses(string teacherId)
    {
        var result = _teacherService.GetTeacherWithClasses(teacherId);

        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Message;
            return RedirectToAction("Index");
        }

        return View(result.Data); // Pass TeachersDto to the View
    }
    
    
    [HttpGet]
    public IActionResult AssignmentForm()
    {
        var result = _teacherService.GetAll();
     
        var teachersDto = result.Data.Select(t => new TeachersDto
        {
            Id = t.Id, // ✅ Include primary key
            TeacherId = t.TeacherId,
            Name = t.Name,
            Email = t.Email,
            Phone = t.Phone,
            Subjectspecialization = t.Subjectspecialization,
            HireDate = t.HireDate,
            Classes = t.Classes.Select(c => new ClasseDto
            {
                
                GradeLevel = c.GradeLevel,
                SectionId = c.SectionId
            }).ToList()
          
        }).ToList();

        return Json(teachersDto);
    }

    [HttpPost]
    public IActionResult Delete([FromBody] TeachersDto teachersDto)
    {
        try
        {
            _teacherService.Delete(teachersDto.Id);
            return Ok(new{message = "Teacher Deleted Successfully"});
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    public IActionResult GetById(int id)
    {
        var result = _teacherService.GetByIdWithClasses(id);
        if (!result.Success) return NotFound( new { message = result.Message });
      
        return Json(result.Data);
    }

    [HttpPost]
    public IActionResult Update([FromBody] TeachersDto teachersDto)
    {
        var result = _teacherService.Update(teachersDto.Id, teachersDto);
        
        if (!result.Success)
            return BadRequest(result.Message);

        return Ok(new {message =result.Message});

    }
    

}