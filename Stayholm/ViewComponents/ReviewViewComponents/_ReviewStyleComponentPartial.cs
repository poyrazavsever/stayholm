using Microsoft.AspNetCore.Mvc;

namespace Stayholm.ViewComponents.ReviewViewComponents
{
    public class _ReviewStyleComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
