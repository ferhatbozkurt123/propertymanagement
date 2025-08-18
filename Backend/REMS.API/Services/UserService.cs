using Microsoft.EntityFrameworkCore;
using REMS.API.Data;
using REMS.API.DTOs;
using REMS.API.Helpers;
using REMS.API.Interfaces;
using REMS.API.Models;

namespace REMS.API.Services
{
    public class UserService : IUserService
    {
        private readonly REMSDbContext _context;
        private readonly PasswordHelper _passwordHelper;
        private readonly JwtHelper _jwtHelper;
        private readonly ILogService _logService;

        public UserService(REMSDbContext context, PasswordHelper passwordHelper, JwtHelper jwtHelper, ILogService logService)
        {
            _context = context;
            _passwordHelper = passwordHelper;
            _jwtHelper = jwtHelper;
            _logService = logService;
        }

        public async Task<AuthResponseDto> LoginAsync(UserLoginDto loginDto, string userIP)
        {
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == loginDto.Email);

            if (user == null || !_passwordHelper.VerifyPassword(loginDto.Password, user.Password))
            {
                await _logService.CreateLogAsync(new LogCreateDto
                {
                    UserId = 0,
                    OperationType = "Login",
                    Description = $"Failed login attempt for email: {loginDto.Email}",
                    Status = "Failed",
                    UserIP = userIP
                });

                throw new UnauthorizedAccessException("Incorrect email or password.");
            }

            var token = _jwtHelper.GenerateToken(user);

            await _logService.CreateLogAsync(new LogCreateDto
            {
                UserId = user.Id,
                OperationType = "Login",
                Description = $"User {user.Email} logged in successfully",
                Status = "Success",
                UserIP = userIP
            });

            return new AuthResponseDto
            {
                Token = token,
                User = new UserResponseDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    Role = user.Role.ToString(),
                    CreatedAt = user.CreatedAt
                }
            };
        }

        public async Task<UserResponseDto> RegisterAsync(UserRegisterDto registerDto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == registerDto.Email))
            {
                throw new InvalidOperationException("Email already exists.");
            }

            if (registerDto.Password != registerDto.ConfirmPassword)
            {
                throw new InvalidOperationException("Passwords do not match.");
            }

            if (!_passwordHelper.IsValidPassword(registerDto.Password))
            {
                throw new InvalidOperationException("Password must be 8-12 characters and include at least one letter, one number, and one special character.");
            }

            var hashedPassword = _passwordHelper.HashPassword(registerDto.Password);

            var user = new User
            {
                Name = registerDto.Name,
                Email = registerDto.Email,
                Password = hashedPassword,
                Role = UserRole.User,
                CreatedAt = DateTime.UtcNow
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<UserResponseDto> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<IEnumerable<UserResponseDto>> GetAllUsersAsync(int page = 1, int pageSize = 10)
        {
            var users = await _context.Users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserResponseDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Role = u.Role.ToString(),
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return users;
        }

        public async Task<UserResponseDto> UpdateUserAsync(int id, UserUpdateDto updateDto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!string.IsNullOrEmpty(updateDto.Email) && updateDto.Email != user.Email)
            {
                if (await _context.Users.AnyAsync(u => u.Email == updateDto.Email))
                    throw new InvalidOperationException("Email already exists.");
                user.Email = updateDto.Email;
            }

            if (!string.IsNullOrEmpty(updateDto.Name))
                user.Name = updateDto.Name;

            if (!string.IsNullOrEmpty(updateDto.Password))
            {
                if (!_passwordHelper.IsValidPassword(updateDto.Password))
                    throw new InvalidOperationException("Password must be 8-12 characters and include at least one letter, one number, and one special character.");
                
                user.Password = _passwordHelper.HashPassword(updateDto.Password);
            }

            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return new UserResponseDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role.ToString(),
                CreatedAt = user.CreatedAt
            };
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            var user = await _context.Users
                .Include(u => u.Properties)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return false;

            // Properties will be automatically deleted due to cascade delete
            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _context.Users.FindAsync(userId);
            if (user == null)
                return false;

            if (!_passwordHelper.VerifyPassword(currentPassword, user.Password))
                return false;

            if (!_passwordHelper.IsValidPassword(newPassword))
                throw new InvalidOperationException("New password must be 8-12 characters and include at least one letter, one number, and one special character.");

            user.Password = _passwordHelper.HashPassword(newPassword);
            user.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<int> GetTotalUsersCountAsync()
        {
            return await _context.Users.CountAsync();
        }
    }
}
