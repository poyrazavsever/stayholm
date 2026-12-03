using Microsoft.AspNetCore.Mvc;

namespace Stayholm.ViewComponents.CategoryViewComponents
{
    public class _CategoryListScriptComponentPartial : ViewComponent
    {

        public IViewComponentResult Invoke()
        {
            return View();
        }

    }

}
