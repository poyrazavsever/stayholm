using Microsoft.AspNetCore.Mvc;
using Stayholm.Models;
using Stayholm.Services.Abstract;

namespace Stayholm.ViewComponents.ReviewViewComponents
{
    public class _ReviewListComponentPartial : ViewComponent    
    {
        private readonly IReviewService _reviewService;

        public _ReviewListComponentPartial(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        // ReviewList.cshtml'den gelen statik "items" listesini çizer.
        // Backend hazır olduğunda _reviewService.GetAllReviewsAsync() ile değiştirilebilir.
        public Task<IViewComponentResult> InvokeAsync(List<ReviewRow> items)
        {
            return Task.FromResult<IViewComponentResult>(View(items));
        }

    }
}
