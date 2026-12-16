using Stayholm.Dtos.ReservationDto;

namespace Stayholm.Services.Abstract
{
    public interface IReservationService
    {

        Task<List<ResultReservationDto>> GetAllReservationsAsync();

        Task CreateReservationAsync(CreateReservationDto createReservationDto);

        Task UpdateReservationAsync(UpdateReservationDto updateReservationDto);

        Task DeleteReservationAsync(string id);

        Task<GetReservationByIdDto> GetReservationByIdAsync(string id);

    }
}
