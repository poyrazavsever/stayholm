using Stayholm.Dtos.ReviewDtos;

namespace Stayholm.Services.Abstract
{
    public interface IReviewService
    {

        Task<List<ResultReviewDto>> GetAllReviewsAsync();

        Task CreateReviewAsync(CreateReviewDto createReviewDto);
        
        Task UpdateReviewAsync(UpdateReviewDto updateReviewDto);

        Task DeleteReviewAsync(string id);

        Task<GetByIdReviewDto> GetReviewByIdAsync(string id);

    }
}
