using Microsoft.AspNetCore.Mvc;

namespace Stayholm.ViewComponents.ReviewViewComponents
{
    public class _ReviewScriptComponentPartial : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
