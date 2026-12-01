using Microsoft.AspNetCore.Mvc;

namespace Stayholm.ViewComponents.AdminLayoutViewComponents
{
    public class _AdminLayoutStyleComponentPartial : ViewComponent
    {
    
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
