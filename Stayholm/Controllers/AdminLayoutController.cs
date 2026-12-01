using Microsoft.AspNetCore.Mvc;

namespace Stayholm.Controllers
{
    public class AdminLayoutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
