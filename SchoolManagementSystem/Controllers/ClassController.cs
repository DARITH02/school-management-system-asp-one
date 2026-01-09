using Microsoft.AspNetCore.Mvc;
using School.Application.Classes.DTOs;
using School.Application.Classes.Interfaces;
using School.Application.Teachers.Interfaces;
using School.Domain.Entities;

namespace Shool.Web.Controllers;

public class ClassController : Controller
{
    private readonly IClassRepository  _classRepository;

    public ClassController(IClassRepository classRepository)
    {
        _classRepository= classRepository;
    }
  
    
    public IActionResult Index()
    {
        return View();
    }

    /*[HttpGet]
    public IActionResult Create()
    {
        var result = _classRepository.GetAll();
        ViewBag.Teacher = result;
        return View();

    }*/
    
    public IActionResult Create(CreateClassDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { message = "Invalid data" });

        var entity = new Class
        {
            
            TeacherId = dto.TeacherId,
            GradeLevel = dto.GradeLevel,
            SectionId = dto.SectionId,
            
        };

        _classRepository.Create(entity);

        return Ok(new { message = "Class assigned successfully" });
    }


    
    
    
}