using Microsoft.AspNetCore.Mvc;

namespace Stayholm.Controllers
{
    public class CategoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
