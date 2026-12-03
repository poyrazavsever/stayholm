using Microsoft.AspNetCore.Mvc;

namespace Stayholm.ViewComponents.CategoryViewComponents
{
    public class _CategoryListStyleComponentPartial : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }

    }
}
