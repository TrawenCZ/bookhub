using Microsoft.AspNetCore.Mvc;

namespace WebMVC.Areas.Admin.Controllers;

public class HomeController : AdminAbstractController
{
    public IActionResult Index()
    {
        return View();
    }
}
