using Microsoft.AspNetCore.Mvc;
using School.Application.Common;
using School.Application.Parents.DTOs;
using School.Application.Parents.Interfaces;

namespace Shool.Web.Controllers;

public class ParentController : Controller
{
    
    private readonly IParentService _parentService;

    public ParentController(IParentService parentService)
    {
        _parentService = parentService;
    }
    // GET
    
    [HttpGet]
    [Route("/Parent/Create")]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Create(CreateParentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return View(dto);
        }

        var result = _parentService.Create(dto);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Parent created successfully.";
            
            return RedirectToAction("Index");
        }
        
        TempData["ErrorMessage"] ="Failed to create parent";
        return View(dto);
        
    }
    
    public IActionResult Index(
        string? search,
        string? sort,
        int page = 1
    )
    {
        const int pageSize = 10;

        var result = _parentService.GetPaged(
            page,
            pageSize,
            search,
            sort
        );

        if (!result.Success)
        {
            TempData["Error"] = result.Message;

            return View(new PagedResult<ParentDto>
            {
                Items = new List<ParentDto>(),
                PageNumber = page,
                PageSize = pageSize,
                TotalItems = 0
            });
        }

        // 🔁 Keep values after submit / pagination
        ViewBag.CurrentFilter = search;
        ViewBag.CurrentSort = sort;
       

        return View(result.Data);
    }

//    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var parent = _parentService.GetById(id);

        
        if (!parent.Success)
            return NotFound(new { message = parent.Message });
        
        return Json(parent.Data);
    }
    
    [HttpPost]
    public IActionResult Update([FromBody] ParentDto dto)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value.Errors.Count > 0)
                .ToDictionary(
                    k => k.Key,
                    v => v.Value.Errors.First().ErrorMessage
                );

            return BadRequest(new { errors });
        }

        var result = _parentService.Update(dto.Id, dto);

        if (!result.Success)
            return BadRequest(new { message = result.Message });

        return Ok(new
        {
            success = true,
            message = result.Message
        });
    }

    [HttpPost]
    public IActionResult Delete([FromBody]  ParentDto dto)
    {
        var result = _parentService.Delete(dto.Id);

        if (!result.Success)
                return BadRequest(new { message = result.Message });

        return Ok(new { message = result.Message });
    }
    
    
    /*
    [HttpPost]
    public IActionResult Edit(int id)
    {
        var result = _parentService.GetById(id);


        return View(result.Data);
    }*/

    /*
    [HttpPost]
    public IActionResult Update(int id, ParentDto dto)
    {
        if (!ModelState.IsValid)
            return View(dto);
        
        var result = _parentService.Update(id, dto);
        if (!result.Success)
        {
            ModelState.AddModelError("",result.Message);
            return View(dto);
        }
        return RedirectToAction(nameof(Index));
    }
    */
    
    
    
    
    
    
    
    
}