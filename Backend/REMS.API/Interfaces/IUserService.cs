using REMS.API.DTOs;
using REMS.API.Models;

namespace REMS.API.Interfaces
{
    public interface IUserService
    {
        Task<AuthResponseDto> LoginAsync(UserLoginDto loginDto, string userIP);
        Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto);
        Task<UserResponseDto> GetUserByIdAsync(int id);
        Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(int page = 1, int pageSize = 10);
        Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto updateDto);
        Task<bool> DeleteUserAsync(int id);
        Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
        Task<int> GetTotalUsersCountAsync();
    }
}
