using Stayholm.Dtos.HouseDtos;
using Stayholm.Services.Abstract;

namespace Stayholm.Services.Concrete
{
    public class HouseService : IHouseService
    {
        public Task CreateHouseAsync(CreateHouseDto createHouseDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteHouseAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ResultHouseDto>> GetAllHousesAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ResultHouseDto> GetHouseByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateHouseAsync(UpdateHouseDto updateHouseDto)
        {
            throw new NotImplementedException();
        }
    }
}
