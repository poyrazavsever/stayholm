using Stayholm.Dtos.AppUserDtos;
using Stayholm.Services.Abstract;

namespace Stayholm.Services.Concrete
{
    public class AppUserService : IAppUserSercice
    {
        public Task CreateAppUserAsync(CreateAppUserDto createAppUserDto)
        {
            throw new NotImplementedException();
        }

        public Task DeleteAppUserAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task<List<ResultAppUserDto>> GetAllAppUsersAsync()
        {
            throw new NotImplementedException();
        }

        public Task<ResultAppUserDto> GetAppUserByIdAsync(string id)
        {
            throw new NotImplementedException();
        }

        public Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto)
        {
            throw new NotImplementedException();
        }
    }
}
