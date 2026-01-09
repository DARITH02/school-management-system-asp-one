using Microsoft.AspNetCore.Mvc;

namespace Shool.Web.Controllers;

public class AccountController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}