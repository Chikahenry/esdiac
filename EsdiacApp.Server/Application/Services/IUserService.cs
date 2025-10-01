using EsdiacApp.Server.Application.DTOs;

namespace EsdiacApp.Server.Application.Services
{
    public interface IUserService
    {
        Task<AuthResponseDto> RegisterAsync(CreateUserDto createUserDto);
        Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
        Task<UserDto> GetUserByIdAsync(Guid id);
        Task<UserDto> UpdateUserAsync(Guid id, UpdateUserDto updateUserDto);
        Task<bool> ChangePasswordAsync(Guid userId, string currentPassword, string newPassword);
        Task<IEnumerable<UserDto>> GetAllUsersAsync();
    }
}
