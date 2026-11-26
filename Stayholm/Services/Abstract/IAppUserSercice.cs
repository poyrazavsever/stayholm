using Stayholm.Dtos.AppUserDtos;

namespace Stayholm.Services.Abstract
{
    public interface IAppUserSercice
    {
        Task<List<ResultAppUserDto>> GetAllAppUsersAsync();

        Task CreateAppUserAsync(CreateAppUserDto createAppUserDto);

        Task UpdateAppUserAsync(UpdateAppUserDto updateAppUserDto);

        Task DeleteAppUserAsync(string id);

        Task<ResultAppUserDto> GetAppUserByIdAsync(string id);
    }
}
